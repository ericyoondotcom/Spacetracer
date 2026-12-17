---
name: final-report-latex
description: Convert writing/final-report.md into the Yale CPSC 4900 LaTeX report (writing/final-report.tex) without changing the author's wording. Use when asked to regenerate, update, or fix the LaTeX/PDF version of the final report, add or fix a citation in it, or polish its formatting.
---

# Final report: Markdown to LaTeX

The author writes `writing/final-report.md` by hand. `writing/md2tex.py` turns it into `writing/final-report.tex`, built on the Yale CPSC 4900 template. `writing/check-integrity.py` proves no words changed.

## The one rule

Never change the author's wording. Don't retype, paraphrase, fix typos, or "improve" any sentence, heading, caption, or list item. Every change to the text has to come from a script. Only two things may change:
- **Citations:** the bracketed inline citations, like `[Turner Whitted, ...]`. These become `\cite{}` links to an IEEE-style bibliography.
- **Typesetting:** quotes, dashes, arrows, spacing, fonts, layout.

If you spot a writing problem, tell the author. Don't fix it.

## 1. Run the converter

From `writing/`:

```
python3 md2tex.py final-report.md ~/Desktop/template.zip final-report.tex
```

- `template.zip` is the template from Overleaf (`main.tex`, `titlepage.tex`, `abstract.tex`, ...). The script reads it directly. If it isn't at that path, ask the author where it is.
- The script stops with an error if a citation matches no rule, matches two, or has no bibliography entry. It also stops if a placeholder string is missing from the template. Fix the cause; don't silence the check.

To compile, work in a scratch folder, never in the repo:

```
B=<scratch dir>/build; mkdir -p $B && cd $B
ln -sfn <repo>/writing/resources resources
cp <repo>/writing/final-report.tex .
pdflatex -interaction=nonstopmode -halt-on-error final-report.tex
pdflatex -interaction=nonstopmode -halt-on-error final-report.tex
grep -E "^!|Warning|Overfull|undefined" final-report.log
```

Run pdflatex twice so citation numbers and the table of contents resolve. The goal is zero errors, zero warnings, and no `Overfull` lines. Don't commit build output (PDF, `.aux`, `.log`).

## 2. Check integrity (required after every change)

From `writing/`:

```
python3 check-integrity.py final-report.md final-report.tex
```

It must print `IDENTICAL` and exit with code 0. It compares every word from the abstract onward, ignoring citations and LaTeX markup.

If it reports differences, work out whether the converter or the checker is wrong. Fix whichever one it is, never the text. If you change the converter's output format (a new command or environment), teach the checker to strip it too. Then confirm the checker still catches a real change: alter one word in a copy of the `.tex` and make sure it fails.

The title page and abstract header aren't covered by the word check. They're filled in from the template's `titlepage.tex` and `abstract.tex` by exact string replacement (`replace_once`). After a change there, diff the generated block against the template file. Only the placeholders and the deliberate changes listed below may differ.

## 3. Citations

### How the converter finds them

An inline citation is any `[...]` not followed by `(` and not preceded by `!`. That is, it's not a link or an image. In `md2tex.py`:
- `CITATION_RULES` maps a key to a unique substring of the citation text.
- `BIBLIOGRAPHY` maps each key to its finished IEEE entry.

Entries are numbered by first appearance. A citation that sits alone in its own paragraph gets attached to the end of the previous prose paragraph, before its final `.` or `:`.

To add a citation:
1. Add a rule to `CITATION_RULES`.
2. Research the source and write its entry in `BIBLIOGRAPHY`.
3. Rerun the converter and the integrity check.

### Researching an entry

- **Style:** IEEE, per the official IEEE Reference Guide. The old PDF URL (`journals.ieeeauthorcenter.ieee.org/.../IEEE_Reference_Guide.pdf`) redirects from IEEE's own server to a Google Doc. Read it as text with `https://docs.google.com/document/d/1j1L96U2NagwWI9MEVDNVKt9pXxRzTH7h3krI3Mb6wZE/export?format=txt`. The document is long, so read it in parts. Plain text doesn't show italics.
- Follow the guide's format for the source type exactly: journal article, book, edited book, online book, website, software, online video, lecture, report. For example:
  - Website: `Author. "Page Title." Website Title. Accessed: Mon. D, YYYY. [Online]. Available: URL`
  - Video: `Owner. Title In Initial Caps. (Release date). Accessed: ... [Online Video]. Available: URL`
  - Software: `Author. Title. (Date). Repository. (version). Accessed: ... [Online]. Available: URL`
- **Verify every field from a primary source.** Use the publisher page, DOI record, copyright page, or the page itself. Useful tricks:
  - `yt-dlp --skip-download --print "%(upload_date)s|%(title)s|%(uploader)s" <url>` gives a video's exact upload date.
  - For a bundled library, read the version from the DLL in the project (`ProductVersion`), then find that version's release date.
- **"Accessed:"** is the date you actually checked the page.
- Some facts only the author knows, such as which term they took a course. Ask; don't guess.
- When a field is uncertain, such as conflicting years or a guessed site title, pick the best-supported value and tell the author, with a confidence level.
- Use `\url{}` for URLs and `--` for page ranges. Entries end with a period unless they end in a URL.

## 4. Manual formatting pass

The converter gets the structure right. A person still needs to look at the pages. Render them and look:

```
gs -q -dNOPAUSE -dBATCH -sDEVICE=png16m -r55 -sOutputFile=pg-%02d.png final-report.pdf
magick pg-01.png pg-02.png pg-03.png pg-04.png pg-05.png +append sheet-0.png
```

For a close look at a page, use about `-r90`. Check for:
- Title page spilling onto a second page (the date ends up on page 2)
- Single lines stranded at the top or bottom of a page
- Figures, algorithm boxes, or headings split from their content
- Blank pages
- Citations left alone on their own line
- Links that aren't cornflower blue
- Large gaps between list items or after figures
- Code names running past the margin

Put fixes in `md2tex.py`, in `STYLE_PREAMBLE` or the render functions, so the next run keeps them. Hand edits to the `.tex` get overwritten. After any formatting change, run the integrity check again and look at the pages again.

### Deliberate changes from the template (keep them unless the author says otherwise)

- The template's biblatex lines are removed, because the bibliography is a hand-built `thebibliography` in IEEE format.
- Title page:
  - Top spacing 0 cm instead of 1 cm.
  - Author and advisor block at `\large` instead of `\Large`.
  - `\Large` restored before the italic "A Senior Thesis..." line.
  - Crest width 0.22 instead of 0.275 of the text width, at `resources/yale-crest.png`.
  - A co-advisor block added, copying the advisor layout.
- The placeholder Acknowledgements page is dropped.
- The author's `##` headings become chapters, in place of the template's sample chapters.
- Added packages and settings:
  - `xcolor` with cornflower blue (#6495ED) for citations and URLs; TOC links stay black.
  - `T1` font encoding, `microtype`, and Inconsolata (`zi4`) for code.
  - `tcolorbox` for algorithm blocks (block quotes that contain a list).
  - Tighter list spacing and small bold-label captions.
  - Settings that prevent stranded single lines, plus `\emergencystretch` and `\raggedbottom`.

## Report back

Tell the author:
- What changed
- That the integrity check printed `IDENTICAL`, with the word count
- Which citation fields are uncertain
- Any writing issues you noticed but didn't touch
