# Interface direction

Deckard is a local evidence workstation for open-source research. Its interface follows the
Stelline design language (the Astryx neutral theme with Stelline's Daylight tokens): a light mist
stage with white surfaces, Figtree type, one rounded pill header, blue for action, large
rounded figures and hairline tables. It keeps the analytic conventions researchers already
read fluently: UTC time, ICD 203 confidence wording and Admiralty-style source grades. It
avoids military or agency costume: no classification-style banners, targeting motifs or
"hacker" neon.

## Principle: color is evidence state

Ink, greys, mist and white carry the layout, and blue marks actions. Other colors appear only
where they say something about the evidence, and the same language is used in the graph,
timeline, record lists, map and tags:

| Meaning | Treatment | Token |
| --- | --- | --- |
| Analyst reviewed / approved | Teal, solid dot, solid edges | `--reviewed` #00866e |
| Machine proposed, awaiting analyst review | Amber, hollow dot, dashed edges | `--proposed` #b87400 |
| Contradiction, failure, destructive action | Red | `--alert` #c9303a |
| Action, selection, events on the map, location nodes | Blue | `--blue` #0064e0 |
| Rejected, archived, cancelled, neutral | Grey | `--rule-strong` #b4c0cc |

The evidence colors pass the dataviz palette checks (lightness band, chroma, color-blind
separation and contrast) on both white and mist. Red and amber are closest for deuteranopia,
so proposed items always carry their second encoding. Tag text uses darker inks on light
washes (#00624f on #e1f3ee, #7d5000 on #fdf1db, #9b1c25 on #fde8e7) to meet WCAG AA.

Base palette: mist #f1f4f7, paper #ffffff, ink #1c2b33, secondary ink #465a69, rule #dde3e9,
control border #b4c0cc, selection #e6f0fd, muted button fill #eaeef2. Status is never conveyed
by color alone: every pill carries its status word, and proposed items use a hollow marker and
dashed rules.

## Type

Figtree (400, 500, 600 and 700), vendored as latin woff2 files under `wwwroot/vendor/figtree`
(SIL OFL 1.1, checksums in `integrity.json`), so the workstation still makes no network
requests. Body text is 16px with tabular numerals. Page titles are weight 700 at
`clamp(32px, 3.3vw, 52px)` with -0.025em tracking; the dashboard headline is larger. Hashes,
offsets and source text use the system monospace stack. Labels are sentence case; nothing is
set below 13px except the map's coordinate grid. Prose uses `--measure` (64ch) with
`text-wrap: pretty`, and headings balance.

## Components

* **Header:** a 64px pill holding the brand, the "Local workspace · UTC" label and the main
  navigation. It is white on the mist dashboard and mist on white workspace pages. Navigation
  links are 44px pills; the current one is filled.
* **Investigation tabs:** the same pill links, left aligned, with the current tab on mist.
* **Buttons:** the primary action is a blue pill with white text. Secondary actions use a grey
  fill with a 10px radius. Quiet actions are ghost buttons, and destructive actions use a red wash.
* **Fields:** inputs and selects are 52px white pills with a #b4c0cc border and a blue focus
  ring; text areas use a 20px radius.
* **Panels:** mist surfaces with a 28px radius and no border, like Stelline figures.
* **Lists and tables:** white, with a 1px rule border, 20px radius and mist table headers.
  The selected row gets the selection wash and a 3px blue inset bar. Review state shows as a
  left rule: solid teal for approved, dashed amber for proposed, red for failed.
* **Stat cards:** the dashboard evidence pipeline uses white cards with weight-700 numerals.
  The overview "analytic workflow" is a status board: one mist panel with a row per phase
  (Collect, Review, Analyse, Publish), each stage named exactly as its tab with its live
  counts (hollow amber "N proposed", plain "N approved", red "N unresolved contradictions")
  and the next step on a white row.
* **Graph and map:** mist canvases with a 28px radius; the graph has a faint dot grid and the
  offline map a coordinate grid.
* **Dialogs:** white, 24px radius, a soft lift shadow and a translucent ink backdrop.

## Layout

```text
[ optional marking strip (Workstation:Marking; empty and hidden by default) ]
( Brand  Local workspace · UTC          Dashboard  Investigations  Processing jobs  Workspace backup )
Investigations / Case title [status]
Overview  Sources  Entities  ...  Reports                      (section tabs)
Page title                                          Secondary  Primary
Lede
Filter toolbar
Record list                      | Inspector (sticky; stacks below 1280px)
Footer: brand, note, links
[ optional marking strip ]
```

All page content is left aligned except the dashboard hero. Empty, loading and error states
are distinct and give a concrete next action. Focus is a 2px blue outline; targets are at
least 44px; reduced motion and forced colors are respected; there is no page-load animation.
Below 900px the header wraps and the navigation scrolls sideways with an edge fade.

The marking text comes from `Workstation:Marking` in the Web app settings. It is empty by
default, which hides both strips; set it only when an organization's own handling policy
requires a banner. It is never a classification decision about imported material.

## Alignment rules

Side-by-side review columns share one top edge: the first list heading/record and first
inspector or empty state start at the grid's top, with section spacing retained between later
blocks. This applies to claims, chronology, locations and relationships. Source import keeps
the browser's inline filename; file selection must not change the alignment of the adjacent
input-method field. Form fields keep their contents at the top of each grid cell, so a taller
native file control or validation message does not stretch adjacent labels.

The Claims heading sits above the review row, keeping its count over the left column; the
claim list or empty state aligns with the inspector box. The heading stays full width when
stacked.
