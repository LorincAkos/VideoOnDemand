# CineLantern – Futtatási útmutató

## A fejlesztéshez használt verziók

- .NET SDK: 10.0
- Angular: 19.2.5
- Node.js: 20.13.1
- npm: 10.5.2

## Konfiguráció 

A Web API és a TranscodeWorker projekt appsettings.json fájljaiban
az alábbi beállítások határozzák meg az adattárolás helyét:

- Database:Path – az SQLite-adatbázis elérési útja.
- VideoStorage:RootPath – a médiaállományok tárolási könyvtára.

Mindkét alkalmazásnak ugyanazt az adatbázist és médiatárolót kell
elérnie. A relatív útvonalak az adott alkalmazás gyökérkönyvtárához
viszonyítva értendők.

A Web API appsettings.json fájljában a TranscodeWorker:BaseUrl
beállítás határozza meg a Worker Service elérését.

## Angular kliens indítása

A frontend könyvtárában futtatandó parancsok:

```bash
npm i
npx ng serve --ssl
```
A kliens elérhető a https://localhost:4200 címen.

## Videók transzkódolása

A transzkódoláshoz FFmpeg és FFprobe szükséges. Az elérhetőségük
az alábbi módok egyikével biztosítható:

- A programokat tartalmazó könyvtár hozzáadásával a PATH környezeti
  változóhoz.
- Az ffmpeg.exe és ffprobe.exe teljes elérési útjának megadásával
  a Worker Service appsettings.json fájljában.

## Demó adminisztrátori fiók

A mellékelt adatbázis az alábbi adminisztrátori tesztfiókot tartalmazza:

- E-mail cím: admin@email.com
- Jelszó: AdminPass