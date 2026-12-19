"""Day 79: the Kodi add-on's text, from a CINEOS film card. Pure Python, no Kodi needed."""

from __future__ import annotations

import importlib.util
from pathlib import Path

LIB = Path(__file__).resolve().parents[1] / "kodi/context.cineos/resources/lib"
spec = importlib.util.spec_from_file_location("kodi_card", LIB / "card.py")
card = importlib.util.module_from_spec(spec)
spec.loader.exec_module(card)

CARD = {
    "film": {"title": "Stalker", "year": 1979, "url": "https://cineosio.com/film/stalker"},
    "what_it_does": "Doubt grows scene by scene.",
    "reads_as": [{"reading": "how_it_ends", "label": "How It Ends", "says": "leaves it open"}],
    "rhymes": [
        {
            "title": "Solaris",
            "year": 1972,
            "closeness": "very close",
            "because": "They share Visual Feeling, and diverge on Grey Area.",
        }
    ],
    "attribution": "From CINEOS (cineosio.com).",
}


def test_render_carries_every_part_and_the_address():
    text = card.render(CARD)
    assert "Doubt grows scene by scene." in text
    assert "How It Ends: leaves it open" in text
    assert "Solaris (1972), very close. They share Visual Feeling" in text
    assert text.endswith("From CINEOS (cineosio.com).")
    assert "https://cineosio.com/film/stalker" in text


def test_render_leaves_out_what_is_missing():
    text = card.render({**CARD, "what_it_does": None, "reads_as": [], "rhymes": []})
    assert "What it does" not in text and "Rhymes with" not in text
    assert text.startswith("Read more:")
