# Vibe coded with Claude. Converts final-report.md into LaTeX using the Yale CPSC 4900 template.
# Usage: python3 md2tex.py final-report.md ~/Desktop/template.zip final-report.tex

import re
import struct
import sys
import zipfile
from pathlib import Path

MD_PATH = Path(sys.argv[1])
TEMPLATE_ZIP = Path(sys.argv[2]).expanduser()
OUT_PATH = Path(sys.argv[3])
CREST_PATH = "resources/yale-crest.png"
MIN_FIGURE_DPI = 150
MAX_FIGURE_WIDTH_MM = 120

CITATION_RULES = [
    ("whitted", "Turner Whitted"),
    ("gdc", "GDC State of the Game Industry"),
    ("fmod", "fmod.com/unity"),
    ("steamaudio", "steam-audio"),
    ("metaxr", "meta-xr-audio-sdk"),
    ("phong", "Bui Tuong Phong"),
    ("kim", "CPSC 5780"),
    ("marschner", "Marschner"),
    ("savioja", "interactiveacoustics.info"),
    ("roginska", "Immersive sound"),
    ("sofa", "sofaconventions.org"),
    ("purehdf", "PureHDF on Github"),
    ("unity", "onaudiofilterread"),
    ("barber", "Virtual Barber Shop (Audio"),
]

BIBLIOGRAPHY = {
    "whitted": r"T. Whitted, ``An improved illumination model for shaded display,'' \textit{Commun. ACM}, vol. 23, no. 6, pp. 343--349, Jun. 1980, doi: 10.1145/358876.358882.",
    "gdc": r"``2026 State of the Game Industry,'' GDC Festival of Gaming, San Francisco, CA, USA, Jan. 2026. Accessed: Dec. 8, 2026. [Online]. Available: \url{https://reg.gdconf.com/2026-SOTI/}",
    "fmod": r"Firelight Technologies. ``FMOD for Unity.'' \textit{FMOD}. Accessed: Dec. 8, 2026. [Online]. Available: \url{https://www.fmod.com/unity}",
    "steamaudio": r"Valve Corp. ``Steam Audio.'' \textit{Steam Audio}. Accessed: Dec. 8, 2026. [Online]. Available: \url{https://valvesoftware.github.io/steam-audio/}",
    "metaxr": r"Meta. ``Meta XR Audio SDK Overview.'' \textit{Meta Developer Center}. Accessed: Dec. 8, 2026. [Online]. Available: \url{https://developers.meta.com/vr/documentation/unity/meta-xr-audio-sdk-unity/}",
    "phong": r"B. T. Phong, ``Illumination for computer generated pictures,'' \textit{Commun. ACM}, vol. 18, no. 6, pp. 311--317, Jun. 1975, doi: 10.1145/360825.360839.",
    "kim": r"T. Kim. (2026). \textit{CPSC 5780: Computer Graphics} [Lectures]. Yale Univ., New Haven, CT, USA.",
    "marschner": r"S. Marschner and P. Shirley, \textit{Fundamentals of Computer Graphics}, 5th ed. Boca Raton, FL, USA: CRC Press, 2022.",
    "savioja": r"L. Savioja, \textit{Room Acoustics Modeling with Interactive Visualizations}, ver. 0.1.0, 2016. Accessed: Dec. 8, 2026. [Online]. Available: \url{https://interactiveacoustics.info/}",
    "roginska": r"A. Roginska and P. Geluso, Eds. \textit{Immersive Sound: The Art and Science of Binaural and Multi-Channel Audio}. New York, NY, USA: Routledge, 2018.",
    "sofa": r"``SOFA conventions.'' \textit{Sofaconventions}. Accessed: Dec. 8, 2026. [Online]. Available: \url{https://www.sofaconventions.org/mediawiki/index.php/SOFA_conventions}",
    "purehdf": r"Apollo3zehn. \textit{PureHDF}. (Jun. 13, 2024). GitHub. (v1.0.0-beta.24). Accessed: Dec. 8, 2026. [Online]. Available: \url{https://github.com/Apollo3zehn/PureHDF}",
    "unity": r"Unity Technologies. ``OnAudioFilterRead(float[], int).'' \textit{Unity Documentation}. Accessed: Dec. 8, 2026. [Online]. Available: \url{https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/onaudiofilterread}",
    "barber": r"LovelyVirus. \textit{Virtual Barber Shop (Audio...Use Headphones, Close Ur Eyes)}. (May 5, 2007). Accessed: Dec. 8, 2026. [Online Video]. Available: \url{https://www.youtube.com/watch?v=IUDTlvagjJA}",
}

TEMPLATE_LINES_TO_DROP = {
    r"\bibliographystyle{plainnat}",
    r"\usepackage[sorting=none]{biblatex}",
    r"\addbibresource{references.bib}",
}

CITE_PATTERN = re.compile(r"(?<!!)\[([^\[\]]+)\](?!\()")
LIST_ITEM = re.compile(r"^(\s*)([-*]|\d+\.)\s+(.*)$")
IMAGE = re.compile(r"!\[([^\]]*)\]\(([^)]+)\)")
IMAGES_ONLY = re.compile(r"(?:\s*!\[[^\]]*\]\([^)]+\))+\s*")
LINK_ONLY = re.compile(r"^\[[^\]]+\]\([^)]+\)$")

STYLE_PREAMBLE = [
    r"\usepackage{xcolor}",
    r"\definecolor{cornflowerblue}{HTML}{6495ED}",
    r"\hypersetup{citecolor=cornflowerblue,urlcolor=cornflowerblue}",
    r"\usepackage[T1]{fontenc}",
    r"\usepackage{microtype}",
    r"\usepackage[varqu,scaled=0.92]{zi4}",
    r"\usepackage{tcolorbox}",
    r"\usepackage{enumitem}",
    r"\setlist{itemsep=0.25em,topsep=0.5em,parsep=0pt}",
    r"\captionsetup{font=small,labelfont=bf}",
    r"\widowpenalty=10000",
    r"\clubpenalty=10000",
    r"\setlength{\emergencystretch}{3em}",
    r"\raggedbottom",
]

cite_order = []


def citation_key(inner):
    matches = [key for key, needle in CITATION_RULES if needle in inner]
    if len(matches) != 1:
        raise SystemExit(f"Citation matched {matches}: [{inner}]")
    return matches[0]


def replace_citations(text):
    def substitute(match):
        key = citation_key(match.group(1))
        if key in cite_order:
            raise SystemExit(f"Citation {key} appears twice")
        cite_order.append(key)
        return f"\x01{key}\x02"
    return CITE_PATTERN.sub(substitute, text)


def escape(text):
    replacements = {
        "\\": r"\textbackslash{}", "&": r"\&", "%": r"\%", "#": r"\#",
        "_": r"\_", "{": r"\{", "}": r"\}", "~": r"\textasciitilde{}", "^": r"\textasciicircum{}",
    }
    return "".join(replacements.get(c, c) for c in text)


def smart_quotes(text):
    parts = text.split('"')
    if len(parts) % 2 == 0:
        raise SystemExit(f"Unbalanced quotes: {text}")
    return "".join(part + ("``" if i % 2 == 0 else "''") for i, part in enumerate(parts[:-1])) + parts[-1]


def convert_inline(text):
    stash = []

    def keep(value):
        stash.append(value)
        return f"\x03{len(stash) - 1}\x04"

    text = re.sub(r"`([^`]+)`", lambda m: keep(r"\texttt{" + escape(m.group(1)) + "}"), text)
    text = re.sub(r"\$[^$]+\$", lambda m: keep(m.group(0)), text)
    text = re.sub(r"\[([^\]]+)\]\(([^)]+)\)", lambda m: keep(r"\href{" + m.group(2).replace("%", r"\%").replace("#", r"\#") + "}{" + convert_inline(m.group(1)) + "}"), text)
    text = re.sub(r"\s*\x01(\w+)\x02", lambda m: keep("~" + r"\cite{" + m.group(1) + "}"), text)

    text = re.sub(r"\*\*(.+?)\*\*", "\x05\\1\x06", text)
    text = re.sub(r"(?<![\w])_(.+?)_(?![\w])", "\x07\\1\x08", text)
    text = escape(text)
    text = smart_quotes(text)
    text = text.replace("→", r"$\rightarrow$").replace("—", "---")
    text = re.sub(r"\b(e\.g|i\.e|c)\. ", r"\1.\\ ", text)
    text = re.sub(r"\bDr\. ", "Dr.~", text)
    text = text.replace("\x05", r"\textbf{").replace("\x06", "}").replace("\x07", r"\emph{").replace("\x08", "}")

    while "\x03" in text:
        text = re.sub(r"\x03(\d+)\x04", lambda m: stash[int(m.group(1))], text)
    return text.strip()


def figure_width(path):
    header = (MD_PATH.parent / path).read_bytes()[:24]
    if header[:8] != b"\x89PNG\r\n\x1a\n":
        return r"0.8\linewidth"
    natural_mm = struct.unpack(">I", header[16:20])[0] / MIN_FIGURE_DPI * 25.4
    return f"{natural_mm:.0f}mm" if natural_mm < MAX_FIGURE_WIDTH_MM else r"0.8\linewidth"


def figure(images, caption_lines, link=None):
    out = [r"\begin{figure}[H]", r"\centering"]
    for index, (alt, path) in enumerate(images):
        if index:
            out.append(r"\par\vspace{0.5em}")
        path = path.removeprefix("./")
        out.append(r"\includegraphics[width=" + figure_width(path) + r",height=0.4\textheight,keepaspectratio,alt={" + convert_inline(alt) + "}]{" + path + "}")
    if link:
        out += [r"\par\vspace{0.5em}", r"{\small " + convert_inline(link) + "}"]
    if caption_lines:
        out.append(r"\caption{" + convert_inline(" ".join(caption_lines)) + "}")
    out.append(r"\end{figure}")
    return out


def attach_citations(out, prose_index, keys):
    if prose_index is None:
        raise SystemExit(f"No paragraph to attach citations {keys} to")
    cites = "~" + ", ".join(r"\cite{" + key + "}" for key in keys)
    paragraph = out[prose_index]
    out[prose_index] = paragraph[:-1] + cites + paragraph[-1] if paragraph[-1] in ".:" else paragraph + cites


def render_list(lines):
    out = []
    stack = []
    for line in lines:
        match = LIST_ITEM.match(line)
        if not match:
            out[-1] += " " + convert_inline(line.strip())
            continue
        indent = len(match.group(1))
        env = "enumerate" if match.group(2)[0].isdigit() else "itemize"
        while stack and indent < stack[-1][0]:
            out.append(r"\end{" + stack.pop()[1] + "}")
        if stack and indent == stack[-1][0] and env != stack[-1][1]:
            out.append(r"\end{" + stack.pop()[1] + "}")
        if not stack or indent > stack[-1][0]:
            stack.append((indent, env))
            out.append(r"\begin{" + env + "}")
        out.append(r"\item " + convert_inline(match.group(3)))
    while stack:
        out.append(r"\end{" + stack.pop()[1] + "}")
    return out


def render_blocks(lines):
    out = []
    prose_index = None
    i = 0
    while i < len(lines):
        line = lines[i]
        if not line.strip():
            i += 1
            continue
        if line.startswith(">"):
            quoted = []
            while i < len(lines) and lines[i].startswith(">"):
                quoted.append(re.sub(r"^> ?", "", lines[i]))
                i += 1
            content = [q for q in quoted if q.strip()]
            if IMAGES_ONLY.fullmatch(content[0]):
                out += figure(IMAGE.findall(content[0]), [c.strip() for c in content[1:]])
            elif any(LIST_ITEM.match(q) for q in quoted):
                out += [r"\begin{tcolorbox}[colback=gray!4,colframe=gray!45,boxrule=0.4pt,arc=1.5pt,left=8pt,right=8pt]"] + render_blocks(quoted) + [r"\end{tcolorbox}"]
            else:
                out += [r"\begin{quote}"] + render_blocks(quoted) + [r"\end{quote}"]
            out.append("")
            continue
        if LIST_ITEM.match(line):
            block = []
            while i < len(lines) and lines[i].strip() and not lines[i].startswith(">"):
                block.append(lines[i])
                i += 1
            out += render_list(block)
            out.append("")
            continue
        block = []
        while i < len(lines) and lines[i].strip() and not lines[i].startswith(">") and not (block and LIST_ITEM.match(lines[i])):
            block.append(lines[i])
            i += 1
        joined = " ".join(line.strip() for line in block)
        if re.fullmatch(r"(\s*\x01\w+\x02\s*)+", joined):
            attach_citations(out, prose_index, re.findall(r"\x01(\w+)\x02", joined))
            continue
        if IMAGES_ONLY.fullmatch(joined):
            following = i
            while following < len(lines) and not lines[following].strip():
                following += 1
            link = None
            if following < len(lines) and LINK_ONLY.match(lines[following].strip()):
                link = lines[following].strip()
                i = following + 1
            out += figure(IMAGE.findall(joined), [], link)
        else:
            prose_index = len(out)
            out.append(convert_inline(joined))
        out.append("")
    return out


def render_body(lines):
    out = []
    sections = []
    for line in lines:
        heading = re.match(r"^(#{2,4}) (.*)$", line)
        if heading:
            sections.append((heading.group(1), heading.group(2), []))
        else:
            sections[-1][2].append(line)
    commands = {"##": r"\chapter", "###": r"\section", "####": r"\subsection"}
    for level, title, content in sections:
        if title == "Bibliography":
            if any(c.strip() for c in content):
                raise SystemExit("Bibliography section is not empty")
            out += render_bibliography()
            continue
        if title == "Abstract":
            out += render_abstract_page(content)
            continue
        out.append(commands[level] + "{" + convert_inline(title) + "}")
        out.append("")
        out += render_blocks(content)
    return out


def render_bibliography():
    if sorted(cite_order) != sorted(BIBLIOGRAPHY):
        raise SystemExit(f"Cited {cite_order} but bibliography has {list(BIBLIOGRAPHY)}")
    out = [r"\clearpage", r"\phantomsection", r"\addcontentsline{toc}{chapter}{\bibname}", r"\begin{thebibliography}{99}", r"\setlength{\itemsep}{0pt}", r"\setlength{\parsep}{0pt}"]
    for key in cite_order:
        out.append(r"\bibitem{" + key + "} " + BIBLIOGRAPHY[key])
    out.append(r"\end{thebibliography}")
    return out


def replace_once(text, old, new):
    if text.count(old) != 1:
        raise SystemExit(f"Expected exactly one {old!r} in template")
    return text.replace(old, new)


def parse_header(lines):
    groups = []
    current = []
    for line in lines + [""]:
        if line.strip():
            current.append(line.strip())
        elif current:
            groups.append(current)
            current = []
    people = []
    for group in groups[1:-1]:
        match = re.fullmatch(r"(.*?) \((?:(.*); )?([^;()\s]+@[^;()\s]+)\)", group[0])
        if not match:
            raise SystemExit(f"Cannot parse header line: {group[0]}")
        name, affiliation, email = match.groups()
        people.append((name + (f" ({affiliation})" if affiliation else ""), email))
    return {"title": groups[0][0].removeprefix("# "), "people": people, "footer": groups[-1]}


def person_lines(person):
    name, email = person
    return convert_inline(name) + "\\\\\n        \\href{" + email + "}{" + email + "}"


def render_title_page(template, header):
    title_head, title_tail = header["title"].split(": ", 1)
    author, *advisors = header["people"]
    department, university, date = header["footer"]

    page = replace_once(template, "\\vspace*{1cm}", "\\vspace*{0cm}")
    page = replace_once(page, "\\Large\n        Your Name", "\\large\n        Your Name")
    page = replace_once(page, "\\textit{A Senior Thesis", "\\Large\n        \\textit{A Senior Thesis")
    page = replace_once(page, "Title of Your Senior Thesis: \\\\\n        CPSC 4900 Senior Thesis Template",
                        convert_inline(title_head) + ": \\\\\n        " + convert_inline(title_tail))
    page = replace_once(page, "Your Name\\\\\n        \\href{first.last@yale.edu}{first.last@yale.edu}", person_lines(author))
    page = replace_once(page, "Advisor: Advisor Name\\\\\n        \\href{first.last2@yale.edu}{first.last2@yale.edu}",
                        "\\\\~\\\\\n        ".join(person_lines(advisor) for advisor in advisors))
    page = replace_once(page, "\\includegraphics[width=0.275\\textwidth]{graphics/yale-crest.png}",
                        "\\includegraphics[width=0.22\\textwidth]{" + CREST_PATH + "}")
    page = replace_once(page, "Department of Computer Science\\\\\n        Yale University\\\\\n        Dec 11, 2025",
                        convert_inline(department) + "\\\\\n        " + convert_inline(university) + "\\\\\n        " + convert_inline(date))
    return page.split("\n")


def render_abstract_page(content):
    header = TEMPLATE_HEADER
    page = TEMPLATE_ABSTRACT[:TEMPLATE_ABSTRACT.index("\\end{center}") + len("\\end{center}")]
    page = replace_once(page, "\\textbf{Title of Your Senior Thesis}", "\\textbf{" + convert_inline(header["title"]) + "}")
    page = replace_once(page, "\\textbf{Your Name}", "\\textbf{" + convert_inline(header["people"][0][0]) + "}")
    return page.split("\n") + [""] + render_blocks(content)


def main():
    global TEMPLATE_HEADER, TEMPLATE_ABSTRACT
    md_lines = MD_PATH.read_text(encoding="utf-8").split("\n")
    body_start = md_lines.index("## Abstract")
    TEMPLATE_HEADER = parse_header(md_lines[:body_start])
    body = replace_citations("\n".join(md_lines[body_start:])).split("\n")

    with zipfile.ZipFile(TEMPLATE_ZIP) as archive:
        main_tex = archive.read("main.tex").decode("utf-8").split("\n")
        title_page = archive.read("titlepage.tex").decode("utf-8")
        TEMPLATE_ABSTRACT = archive.read("abstract.tex").decode("utf-8")
    preamble = [line for line in main_tex[:main_tex.index(r"\begin{document}")] if line.strip() not in TEMPLATE_LINES_TO_DROP]

    document = preamble + STYLE_PREAMBLE + [r"\begin{document}", ""] + render_title_page(title_page, TEMPLATE_HEADER) + [
        "", "{", r"  \hypersetup{linkcolor=black}", r"  \tableofcontents", "}", "", r"\clearpage", ""
    ] + render_body(body) + ["", r"\end{document}", ""]
    OUT_PATH.write_text(re.sub(r"\n{3,}", "\n\n", "\n".join(document)), encoding="utf-8")


main()
