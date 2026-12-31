[![GitHub release](https://flat.badgen.net/github/release/adasjusk/Announcer)](https://github.com/adasjusk/Announcer)
[![LabAPI Version](https://flat.badgen.net/static/LabAPI%20Version/v2.0.0)](https://github.com/northwood-studios/LabAPI)
[![License](https://flat.badgen.net/github/license/adasjusk/Announcer)](https://github.com/adasjusk/Announcer/blob/main/LICENSE)
# Announcer
An SCP:SL plugin that scans the facility and announces who is still alive. Requires LabAPI, not Exiled.

> [!NOTE]
> So this is a Announcer updated version of this [Thundermaker300/Scanner](https://github.com/Thundermaker300/Scanner) <br>
> but this repo aims to update it and fix bugs

Config (`config.yml`):
```yaml
# Automatically detect language from the server config, translation files or the system
auto_detect_language: false
# Language code to use (EN, DE, PL, LT, FR) when auto_detect_language is false
language: EN
# Perform regular scanning throughout the round
regular_scanning: true
# Time in seconds the scan takes to complete
scan_length: 90
# Continue scanning after the nuke detonates?
scan_after_nuke: false
# Minutes to wait after a scan finishes before announcing next scan
delay_after_scan_minutes: 9
```
The texts are in a separate file for each language (`Langs_EN`, `Langs_DE`, `Langs_PL`, `Langs_LT`, `Langs_FR`) in the same folder.

CASSIE only knows English words, so the spoken text is English in every language. The captions are translated. Files made by version 4.0 or older keep their old texts: delete the `Langs_` files to get the new ones.