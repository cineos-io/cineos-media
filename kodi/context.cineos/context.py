"""Context-menu entry: show the CINEOS card for the selected movie."""

import json
import urllib.error
import urllib.parse
import urllib.request

import xbmc
import xbmcaddon
import xbmcgui
from resources.lib import card

ADDON = xbmcaddon.Addon()
BASE = "https://cineosio.com/api/platform/v1/card"


def _query():
    tmdb = xbmc.getInfoLabel("ListItem.UniqueID(tmdb)")
    if tmdb:
        return {"tmdb_id": tmdb}
    imdb = xbmc.getInfoLabel("ListItem.UniqueID(imdb)") or xbmc.getInfoLabel("ListItem.IMDBNumber")
    if imdb.startswith("tt"):
        return {"imdb_id": imdb}
    return None


def main():
    query = _query()
    title = xbmc.getInfoLabel("ListItem.Title") or "CINEOS"
    if query is None:
        xbmcgui.Dialog().ok("CINEOS", card.NO_ID)
        return
    url = BASE + "?" + urllib.parse.urlencode(query)
    agent = {"User-Agent": "context.cineos/0.1.0 (Kodi)"}
    request = urllib.request.Request(url, headers=agent)  # noqa: S310 (fixed https BASE)
    try:
        # The address is the fixed https BASE above, never user input.
        with urllib.request.urlopen(request, timeout=10) as response:  # noqa: S310
            body = json.loads(response.read().decode("utf-8"))
    except urllib.error.HTTPError as exc:
        xbmcgui.Dialog().ok("CINEOS", card.NOT_READ if exc.code == 404 else card.UNREACHABLE)
        return
    except (urllib.error.URLError, TimeoutError, ValueError):
        xbmcgui.Dialog().ok("CINEOS", card.UNREACHABLE)
        return
    xbmcgui.Dialog().textviewer(f"{title}: CINEOS", card.render(body))


if __name__ == "__main__":
    main()
