# Vibe coded with Claude. Checks that final-report.tex keeps every word of final-report.md, from the abstract onward.
# Usage: python3 check-integrity.py final-report.md final-report.tex

import difflib
import re
import sys
from pathlib import Path

md = Path(sys.argv[1]).read_text(encoding="utf-8")
tex = Path(sys.argv[2]).read_text(encoding="utf-8")

md = md[md.index("## Abstract") + len("## Abstract"):]
removed_citations = re.findall(r"(?<!!)\[[^\[\]]+\](?!\()", md)
md_text = re.sub(r"\s*(?<!!)\[[^\[\]]+\](?!\()", "", md)
md_text = re.sub(r"^## Bibliography\s*$", " ", md_text, flags=re.M)
md_text = re.sub(r"!\[([^\]]*)\]\(\./([^)]+)\)", r" \1 <\2> ", md_text)
md_text = re.sub(r"\[([^\]]*)\]\(([^)]+)\)", r" \1 <\2> ", md_text)
md_text = re.sub(r"^#+ ", " ", md_text, flags=re.M)
md_text = re.sub(r"^>[ ]?", " ", md_text, flags=re.M)
md_text = re.sub(r"^\s*(?:[-*]|\d+\.)\s+", " ", md_text, flags=re.M)
md_text = re.sub(r"\*\*|`", "", md_text)
md_text = re.sub(r"(?<!\w)_(.+?)_(?!\w)", r"\1", md_text)

abstract_marker = "\\textbf{Abstract}\n\\end{center}"
body = tex[tex.index(abstract_marker) + len(abstract_marker):tex.index(r"\begin{thebibliography}")]
body = re.sub(r"\\includegraphics\[[^\]]*alt=\{([^}]*)\}\]\{([^}]+)\}", r" \1 <\2> ", body)
body = re.sub(r"\\href\{([^}]+)\}\{([^}]*)\}", r" \2 <\1> ", body)
body = re.sub(r"\\cite\{\w+\}, (?=\\cite)", "", body)
body = re.sub(r"\s*~?\\cite\{\w+\}", "", body)
body = re.sub(r"\\addcontentsline\{[^}]*\}\{[^}]*\}\{[^}]*\}", " ", body)
body = re.sub(r"\\(?:begin|end)\{\w+\}(\[[^\]]*\])?", " ", body)
body = re.sub(r"\\(?:vspace\*?|hypersetup)\{[^}]*\}", " ", body)
body = re.sub(r"\\(?:tableofcontents|clearpage|cleardoublepage|phantomsection|centering|noindent|vfill|par|item|LARGE|bfseries|small)\b", " ", body)
body = re.sub(r"\\(?:chapter\*?|section|subsection|caption|textbf|emph|texttt)\{", "{", body)
body = body.replace(r"$\rightarrow$", "→").replace("---", "—").replace("``", '"').replace("''", '"')
body = body.replace(r"\\", " ").replace(r"\ ", " ").replace("~", " ")
math_spans = re.findall(r"\$[^$]+\$", body)
body = re.sub(r"\$[^$]+\$", "\x00", body)
body = body.replace("\\{", "\x02").replace("\\}", "\x03")
body = re.sub(r"\\([%#_&])", "\x01\\1", body)
body = body.replace("{", "").replace("}", "")
body = re.sub(r"\x01(.)", r"\1", body).replace("\x02", "{").replace("\x03", "}")
for span in math_spans:
    body = body.replace("\x00", span, 1)

md_words = md_text.split()
tex_words = body.split()
diff = list(difflib.unified_diff(md_words, tex_words, "markdown", "latex", lineterm="", n=2))
print(f"citations removed from markdown: {len(removed_citations)}")
for citation in removed_citations:
    print("   ", citation)
print(f"markdown words: {len(md_words)}, latex words: {len(tex_words)}")
print("IDENTICAL" if not diff else "\n".join(diff))
sys.exit(1 if diff else 0)
