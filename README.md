# Cholao

[![CI/CD](https://github.com/Archives-Videogames-Studio/CholaoJam/actions/workflows/pipeline.yaml/badge.svg?branch=main)](https://github.com/Archives-Videogames-Studio/CholaoJam/actions/workflows/pipeline.yaml)
[![Versión](https://img.shields.io/github/v/tag/Archives-Videogames-Studio/CholaoJam?label=versi%C3%B3n&color=F4A62A)](https://github.com/Archives-Videogames-Studio/CholaoJam/tags)
![Google Play](https://img.shields.io/badge/Google_Play-beta_cerrada-34A853?logo=googleplay&logoColor=white)
![Unity](https://img.shields.io/badge/Unity-6000.7.0f1-222222?logo=unity&logoColor=white)
![Android](https://img.shields.io/badge/Android-API_26%2B-3DDC84?logo=android&logoColor=white)
![FMOD](https://img.shields.io/badge/FMOD-2.03.15-222222?logo=fmod&logoColor=white)

Juego 2D para Android en el que atiendes un puesto de cholados en Cristo Rey. Escuchas a cada cliente, interpretas sus pistas y le preparas el cholado que quiere con tres minijuegos: hielo, sirope y fruta.

Hecho en Colombia por **Archives Videogames Studio**.

|                 |                                       |
| --------------- | ------------------------------------- |
| **Estado**      | Beta cerrada en Google Play           |
| **Paquete**     | `com.archives.cholao`                 |
| **Motor**       | Unity 6000.7.0f1 (URP)                |
| **Audio**       | FMOD 2.03.15                          |
| **Android**     | Mínimo API 26, objetivo API 36, ARM64 |
| **Orientación** | Horizontal                            |

## Contenido

- [Cómo se juega](#cómo-se-juega)
- [Abrir el proyecto](#abrir-el-proyecto)
- [Estructura](#estructura)
- [Cómo funciona el código](#cómo-funciona-el-código)
- [Agregar contenido](#agregar-contenido)
- [Tests](#tests)
- [CI/CD](#cicd)
- [Publicar una versión](#publicar-una-versión)
- [Pendientes](#pendientes)
- [Licencias y privacidad](#licencias-y-privacidad)

## Cómo se juega

1. El cliente llega al puesto y dice qué se le antoja.
2. Usas los botones para entenderlo:
   - **OIGA:** repite su pedido, con las palabras clave resaltadas.
   - **MIRE:** muestra su reacción ante el ingrediente seleccionado.
   - **VEA:** entrega el cholado. Solo aparece cuando está completo.
3. Preparas cada ingrediente en su minijuego. El hielo siempre va primero.
4. El cliente reacciona según qué tan cerca quedaste de lo que quería.
5. Cuando no quedan clientes, vuelves al mapa.

| Ingrediente | Mecánica                                        | Táctil   | Teclado |
| ----------- | ----------------------------------------------- | -------- | ------- |
| Hielo       | Mantener y soltar al llegar a la marca          | Mantener | Espacio |
| Sirope      | Mantener y soltar con la aguja en la zona verde | Mantener | Espacio |
| Fruta       | Cortar cuando la barra pase por la línea ideal  | Cortar   | Espacio |

### Flujo de escenas

```mermaid
flowchart LR
    Splash[SplashScreen] --> Menu[MainMenu]
    Menu --> Mapa[Map]
    Mapa --> Puesto[CristoRey]
    Puesto <--> Hielo
    Puesto <--> Sirope
    Puesto <--> Fruta
    Puesto -- sin más clientes --> Mapa
```

Los minijuegos se cargan de forma aditiva sobre `CristoRey`, que se oculta mientras se juegan.

### Puntuación

Cada ingrediente tiene tres niveles: bajo (0), medio (1) y alto (2). Se compara lo que quería el cliente, lo que elegiste y lo que te salió en el minijuego.

| Caso                                                        | Puntos |
| ----------------------------------------------------------- | ------ |
| Elegiste bien y te salió exacto                             | 2      |
| Elegiste bien y quedaste a un nivel                         | 1      |
| Elegiste mal, pero el resultado coincidió con lo que quería | 1      |
| Cualquier otro caso                                         | 0      |

Con los tres ingredientes, el máximo es 6:

| Total | Reacción del cliente |
| ----- | -------------------- |
| 5 o 6 | Perfecto             |
| 3 o 4 | Bien                 |
| 0 a 2 | Mal                  |

Los umbrales son proporcionales, así que siguen funcionando si una receta tiene más o menos ingredientes.

## Abrir el proyecto

**Necesitas** Unity **6000.7.0f1**. Para compilar en Android, instala también el módulo _Android Build Support_ con SDK, NDK y OpenJDK.

1. Clona el repositorio y cambia a la rama `dev`.
2. Agrega la carpeta en Unity Hub y ábrela con esa versión.
3. Abre `Assets/Scenes/Menus/SplashScreen.unity` y pulsa Play.

Para editar el audio, abre el proyecto de FMOD Studio que está en la carpeta `Cholao/`.

## Estructura

```
.github/             Pipeline y smoke test
Assets/
  Editor/            Build manual del AAB
  Scenes/            Menus, Interfaz y Minigames
  ScriptableObjetcs/ Clientes e ingredientes
  Scripts/           Código del juego
  Test/              Tests EditMode y PlayMode
Cholao/              Proyecto de FMOD Studio
docs/                Política de privacidad
fastlane/            Publicación en Google Play
```

El código está organizado por funcionalidad, dentro del ensamblado `Game`:

| Carpeta     | Qué contiene                                                   |
| ----------- | -------------------------------------------------------------- |
| `Core`      | Estado de la partida, cortina de transición y carga de escenas |
| `Clients`   | Llegada, movimiento, perfil y secuencia de clientes            |
| `Dialogue`  | Pedidos y reacciones en pantalla                               |
| `Machines`  | Selección de máquina y entrada a los minijuegos                |
| `Minigames` | Base común y mecánica de cada minijuego                        |
| `Cholado`   | Ingredientes, evaluación y dibujo del vaso                     |
| `Audio`     | Música adaptativa y volumen                                    |
| `UI`        | Menú principal y tutorial                                      |

`Limon` y `Lechera` son minijuegos en prototipo: su código está en el repo, pero no forman parte del juego actual.

## Cómo funciona el código

```mermaid
sequenceDiagram
    participant S as ClientSequenceManager
    participant E as CholadoGameState
    participant D as DialogueController
    participant M as IngredientMinigame
    participant V as CholadoEvaluator

    S->>E: SetCurrentClient
    S->>D: PlayDialogue (pedido)
    loop Por cada ingrediente
        M->>E: SetSelection
        M->>E: SetResult
    end
    S->>E: GetReactionLine
    E->>V: Evaluate
    V-->>E: SatisfactionLevel
    S->>D: PlayReaction
    S->>S: Siguiente cliente o mapa
```

Piezas clave:

- **`ClientSequenceManager`** dirige la jornada: trae a cada cliente, responde a los botones y vuelve al mapa.
- **`CholadoGameState`** guarda el cliente actual y el progreso de cada ingrediente. Persiste entre escenas.
- **`IngredientMinigame`** es la clase base de los minijuegos: elegir nivel, jugar, guardar, mostrar el resultado y volver. Cada minijuego solo define su mecánica.
- **`CholadoEvaluator`** y **`MinigameRules`** contienen las reglas como funciones puras, sin depender de escenas, para poder probarlas fácilmente.
- **`IngredientDefinition`** y **`ClientProfile`** son ScriptableObjects: clientes e ingredientes se configuran como datos.

## Agregar contenido

**Un cliente**

1. Crea un asset con _Create → Cholao → Client Profile_.
2. Completa diálogos, palabras clave, receta, reacciones y sprites.
3. Agrégalo a la lista `clients` del `ClientSequenceManager` en la escena `CristoRey`.

**Un ingrediente**

1. Crea un asset con _Create → Cholao → Ingredient_. Indica su nombre, la escena del minijuego y qué ingrediente necesita antes, si aplica.
2. Crea la escena con un controlador que herede de `IngredientMinigame` y agrégala a Build Settings.
3. Agrega la máquina y el ingrediente, en el mismo orden, en `ChangeMachineButton`.
4. Agrega sus sprites en `extraLayers` de `CholadoVisual`.
5. Inclúyelo en la receta de los clientes que lo pidan.

## Tests

Se ejecutan en Unity desde _Window → General → Test Runner_, y en cada pull request a `main`.

| Modo         | Qué comprueba                                                                                    |
| ------------ | ------------------------------------------------------------------------------------------------ |
| **EditMode** | Puntuación, reglas de los minijuegos, datos completos, y escenas o prefabs sin referencias rotas |
| **PlayMode** | Una ronda de cada minijuego en su escena real y la jornada completa con todos los clientes       |

## CI/CD

El pipeline está en `.github/workflows/pipeline.yaml` y usa GitHub Actions, GameCI y Fastlane.

```mermaid
flowchart LR
    PR[PR o merge a main] --> T[Tests<br/>EditMode y PlayMode]
    T --> B[Build<br/>APK y AAB firmados]
    B --> S[Smoke test<br/>emulador Android]
    S --> Q{¿Es main?}
    Q -- Sí --> P[Google Play<br/>beta cerrada]
    Q -- No --> F[Fin]
```

- **Push a `dev`:** no ejecuta nada.
- **Pull request a `main`:** corre tests, build y smoke test, sin publicar.
- **Merge a `main`:** hace todo lo anterior y publica en la beta cerrada.

El smoke test instala el APK, abre el juego, espera 45 segundos y comprueba que siga abierto. La captura y el log quedan en el artifact `smoke-test`.

### Secrets

Se configuran en _Settings → Secrets and variables → Actions_:

| Secret                                           | Contenido                                 |
| ------------------------------------------------ | ----------------------------------------- |
| `UNITY_EMAIL`, `UNITY_PASSWORD`                  | Cuenta de Unity para activar la licencia  |
| `ANDROID_KEYSTORE_BASE64`                        | Keystore de subida en base64              |
| `ANDROID_KEYSTORE_PASS`                          | Contraseña del keystore                   |
| `ANDROID_KEYALIAS_NAME`, `ANDROID_KEYALIAS_PASS` | Alias de la clave y su contraseña         |
| `GOOGLE_PLAY_KEY`                                | JSON de la service account de Google Play |

> **Nunca subas keystores, contraseñas ni archivos JSON de credenciales al repositorio.**

## Publicar una versión

1. Trabaja en `dev` y abre una pull request a `main`.
2. Espera a que los checks estén en verde y haz el merge.
3. El pipeline sube la versión a la beta cerrada. Los testers la reciben cuando Google la aprueba.

El número de versión sale de los tags de Git:

| Tag más reciente en `main` | Versión generada |
| -------------------------- | ---------------- |
| `v1.0`                     | `1.0.N`          |
| `v1.1`                     | `1.1.N`          |

`N` es la cantidad de commits desde el tag, y el _version code_ se calcula a partir de esa versión.

- Crea un tag solo para cambiar de versión, sobre el último commit de `main` y antes del merge que quieres publicar.
- Usa siempre **dos números** (`v1.1`, no `v1.1.0`). Con tres, los commits no se cuentan y Google Play rechaza la subida por version code repetido.

## Pendientes

- [ ] Al volver del mapa a `CristoRey`, `CholadoGameState` conserva referencias a objetos de la escena anterior.
- [ ] Si se abre un minijuego mientras suena OIGA, el panel de diálogo queda abierto al regresar.
- [ ] En el minijuego de hielo, tocar de nuevo justo después de soltar reinicia el llenado extra.

## Licencias y privacidad

- **Código, arte y música:** la licencia está por definir. Mientras tanto, todos los derechos están reservados.
- **FMOD:** Made using FMOD Studio by Firelight Technologies Pty Ltd. Se rige por su propia licencia (`Assets/Plugins/FMOD/LICENSE.txt`).
- **Fuentes y otros paquetes de terceros:** conservan sus licencias originales.
- **Privacidad:** el juego no recopila datos personales. Consulta la [política de privacidad](docs/privacy-policy.html).