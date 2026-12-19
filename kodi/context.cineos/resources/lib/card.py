"""Turn a CINEOS film card (GET /api/platform/v1/card) into text for Kodi's text viewer.
Pure Python, no Kodi imports, so it can be tested anywhere."""

NO_ID = "This film has no TMDB or IMDb id in your library, so CINEOS cannot find it."
NOT_READ = "CINEOS has not read this film yet."
UNREACHABLE = "CINEOS could not be reached. Try again in a moment."


def render(card):
    film = card["film"]
    lines = []
    if card.get("what_it_does"):
        lines += ["[B]What it does to you[/B]", card["what_it_does"], ""]
    if card.get("reads_as"):
        lines.append("[B]How it reads[/B]")
        lines += [f"{r['label']}: {r['says']}" for r in card["reads_as"]]
        lines.append("")
    if card.get("rhymes"):
        lines.append("[B]Rhymes with[/B]")
        for r in card["rhymes"]:
            lines.append(f"{r['title']} ({r['year']}), {r['closeness']}. {r['because']}")
        lines.append("")
    lines.append(f"Read more: {film['url']}")
    lines.append(card.get("attribution", ""))
    return "\n".join(lines).strip()
