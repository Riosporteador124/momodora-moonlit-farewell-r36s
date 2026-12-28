<h1 align="center">Momodora: Moonlit Farewell</h1>
<p align="center"><strong>Port por Dani · R36S Max</strong><br>PC · R9 · 35 FPS</p>
<p align="center">
  <a href="https://github.com/Riosporteador124/momodora-moonlit-farewell-r36s/releases/tag/r36s-2026-12-27"><img src="portada.webp" width="620" alt="Dani · Momodora Moonlight Farewell · R36S Port"></a>
</p>
<p align="center">
  <a href="https://github.com/Riosporteador124/momodora-moonlit-farewell-r36s/releases/download/r36s-2026-12-27/momodora-moonlit-farewell-r36s.zip"><img src="https://img.shields.io/badge/Descargar_port-ZIP-c81f35?style=for-the-badge" alt="Descargar port en ZIP"></a>
  <a href="https://riosporteador124.github.io/ports-by-dani/#ports"><img src="https://img.shields.io/badge/Ports_by_Dani-Catálogo-24292f?style=for-the-badge" alt="Catálogo de Ports by Dani"></a>
</p>
<p align="center"><a href="#instalación">Instalación</a> · <a href="#controles">Controles</a> · <a href="#partidas-y-diagnóstico">Ayuda</a> · <a href="https://github.com/Riosporteador124/momodora-moonlit-farewell-r36s/releases/tag/r36s-2026-12-27">Ver release</a></p>

**Sistemas compatibles según Dani** · dArkOSClone · ArkOSClone · dArkOSRE · dArkOSEN · DavOS

**Port de Dani · R9** · Prepara los recursos de la edición de Windows para jugar en R36S Max con controles físicos, guardado local y un perfil gráfico adaptado a la pantalla.

**Estado en PortsDani · 100 % · Publicado**

**[Comprar Momodora: Moonlit Farewell en Steam](https://store.steampowered.com/app/1747760/?l=spanish)**

> **Antes de comprar** · R9 requiere la compilación `17222096` de Windows x64. Comprueba que tienes acceso a esa compilación, ya que Steam puede distribuir una versión más reciente.

[Rendimiento](#compatibilidad-y-rendimiento) · [Código](#código-del-port) · [Contribuidores](#contribuidores) · [Licencias](#licencias-y-créditos)

> Necesitas tu propia copia del juego. Descarga **momodora-moonlit-farewell-r36s.zip** en Releases. Los archivos automáticos «Source code» de GitHub solo contienen el repositorio. Respalda tus partidas y datos originales antes de instalar.

| Requisito | Detalle |
|---|---|
| Edición de entrada | Windows x64 · compilación 17222096 · Unity 2019.4.18f1 con Mono |
| Firmware compatible | **DavOS** · Compatibilidad indicada por Dani |
| Sistema | Linux AArch64, ARMv7, OpenGL ES 3 y texturas ASTC |
| Port | 146.3 MiB de descarga · 320.8 MiB descomprimido, sin contar tus datos |
| Espacio de preparación | 6 GiB adicionales a los originales |
| Carpeta de entrada | `ports/momodoramf/gamedata/` |

## Instalación

1. Descomprime el port en `ports/`. El archivo `.sh` y la carpeta `momodoramf/` deben quedar al mismo nivel.
2. Copia desde Windows **las dos carpetas completas** indicadas abajo. Respeta mayúsculas y minúsculas. El ejecutable de Windows y sus complementos no son necesarios.
3. Deja **6 GiB libres adicionales** a los datos originales en la unidad donde vas a preparar el juego. Elige uno de los dos métodos.

| Datos originales | Destino desde la carpeta del port |
|---|---|
| Recursos de Unity | `gamedata/MomodoraMoonlitFarewell_Data/` |
| Mono | `gamedata/MonoBleedingEdge/` |

**Desde Windows** · Ejecuta `momodoramf/Preparar en Windows.cmd` con las herramientas incluidas. Espera la confirmación y copia el lanzador y la carpeta preparada a Ports. Es la opción recomendada si la consola tiene poco espacio.

**Desde la consola** · Abre el juego desde Ports. El preparador comprueba los datos, obtiene el módulo ARMv7, convierte los recursos y valida el resultado. Select + Start cancela la preparación. Al volver a abrir se aprovechan las etapas completadas.

**Sin conexión** · Coloca `UnitySetup-Android-Support-for-Editor-2019.4.18f1.exe` en `momodoramf/gamedata/`. El preparador comprueba la versión del módulo. Con conexión puede obtenerlo del servidor oficial de Unity.

## Controles

Las letras corresponden a la disposición habitual de R36S. Si tu firmware intercambia las letras, guíate por la posición física con el perfil predeterminado de PortMaster.

| Control | Acción |
|---|---|
| Cruceta o stick izquierdo | Desplazarse |
| Arriba | Interactuar cuando aparezca la indicación |
| B · inferior | Confirmar en menús o saltar en partida |
| A · derecho | Cancelar en menús o esquivar en partida |
| Y · izquierdo | Ataque cuerpo a cuerpo |
| X · superior | Usar objeto |
| R1 | Ataque a distancia |
| R2 | Correr |
| Start | Pausa |
| Select | Mapa |
| R3 (pulsar el stick derecho) | Mostrar u ocultar los FPS. El contador empieza oculto. |
| Select + Start | Salir del juego. Guarda antes de cerrar. |

**Interacción y movimiento** · Acércate al objeto y pulsa arriba. Para correr, combina la dirección con R2. Si el personaje se mueve solo, prueba primero la cruceta y revisa la calibración del stick izquierdo. El lector aplica una zona muerta de 0,20 por eje.

[Consultar el código del mando](src/momodoramf/source/MoonPad.cs)

## Compatibilidad y rendimiento

| Recorrido en `Well01` | Medición en R36S Max |
|---|---|
| Primera prueba de 75 segundos | 34,91 FPS |
| Segunda prueba de 75 segundos | 34,98 FPS |

Ambos recorridos incluyeron movimiento, saltos y ataques. R9 reduce las copias de imagen y reparte el trabajo del motor entre varios núcleos. Al entrar por primera vez en una zona puede haber un tirón breve.

Las cifras de la guía de PortsDani corresponden a estas escenas. El rendimiento puede variar según la zona, la temperatura y el firmware.

**R9** · El perfil se diseñó para R36S Max. La superficie de salida es de 640 × 480 y el área de juego mide 640 × 360. Las bandas superior e inferior son normales en este perfil.

- **Imagen** · Se desactivó el posprocesado de PC por un fallo de resplandor en la GPU de la Max. El brillo y las viñetas pueden diferir. El menú conserva los degradados y omite las partículas de los aros para evitar un recuadro blanco.
- **Alcance** · Sin servicios de Steam ni vibración. La R36S estándar, la preparación completa en consola y las zonas posteriores requieren más pruebas.

En RK3326 con Linux 4.4, KMSDRM y Mali-G31 r13p0 compatible se seleccionan las bibliotecas gráficas ARMhf locales. Otros perfiles conservan los controladores del firmware. Busca `MOMODORAMF_GRAPHICS` en `reports/ports.log` para identificar el perfil.

## Partidas y diagnóstico

Las rutas de esta sección parten de `ports/momodoramf/`. Respalda **`saves/`** antes de actualizar. El lanzador dirige la configuración a `saves/config/` y el estado a `saves/state/`. Conserva la carpeta completa para trasladar el progreso.

| Síntoma | Qué revisar |
|---|---|
| Falta una carpeta de Windows | Comprueba que `MomodoraMoonlitFarewell_Data/` está directamente en `gamedata/`. |
| El preparador rechaza un archivo | Revisa `reports/instalacion.log` y recupera el archivo de la compilación indicada. |
| Aparece «Unity incorrecto» | Comprueba el instalador ARMv7 de Unity 2019.4.18f1. |
| La preparación parece detenida | Consulta `reports/install.status` y el espacio libre antes de reiniciar. |
| El juego vuelve a Ports | Guarda `reports/ports.log` antes de volver a abrirlo. Comprueba ARMv7, GLES 3 y el perfil gráfico. |

Si falta el sonido, incluye en la incidencia las líneas de `momodoramf/reports/ports.log` que mencionen `momodoramf/audio` o `ALSA`.

## Verificar la descarga

Compara el resultado con [SHA256SUMS.txt](SHA256SUMS.txt) antes de descomprimir. Si difiere, vuelve a descargar el ZIP de esta revisión.

<details>
<summary>Comandos para Windows y Linux</summary>

Desde la carpeta de descargas, en PowerShell

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath '.\momodora-moonlit-farewell-r36s.zip'
```

En Linux

```bash
sha256sum momodora-moonlit-farewell-r36s.zip
```

SHA-256 del port · `9764fd57d835d3b4cce061da4646e5d50656ce023c74c09f93bcac090b404b86`

</details>

## Código del port

[Lanzador](src/Momodora%20Moonlit%20Farewell.sh) · [Preparador](src/momodoramf/preparar.py) · [Sesión](src/momodoramf/launch.sh) · [Compatibilidad](src/momodoramf/compat/portcompat.sh)

La carpeta [src/](src/) recoge archivos del port para consulta. El ZIP de Releases incluye además los ejecutables, bibliotecas y herramientas de esta revisión.

Para [informar de un problema](https://github.com/Riosporteador124/momodora-moonlit-farewell-r36s/issues), indica consola, firmware, versión del port, edición de entrada y pasos para reproducirlo. Adjunta solo el fragmento pertinente del registro después de quitar datos personales. Evita subir archivos del juego o partidas.

<details>
<summary>Plantilla para informar de un problema</summary>

```text
Juego y revisión del port —
Modelo de consola y firmware —
Versión del juego original —
Preparación en consola o Windows —
Instalación nueva o actualización —
Zona, misión o menú donde ocurrió —
Tiempo aproximado desde que abrí el juego —
Pasos para repetir el problema —
Resultado esperado y qué ocurrió —
FPS medidos, si corresponde —
Registro o captura adjunta —
```

</details>

## Contribuidores

- **[Dani](https://github.com/Riosporteador124)** · Autor y responsable de la adaptación.
- **ChatGPT (OpenAI)** · Asistencia con IA en la revisión técnica y la documentación.
- **Gemini (Google)** · Asistencia con IA en las optimizaciones de la revisión R9.

## Licencias y créditos

Este proyecto es independiente. Los nombres y recursos del juego pertenecen a sus respectivos titulares. Los avisos de cada componente se conservan por separado.

- **Herramientas** · [PortMaster-Unity](avisos/licenses/PortMaster-Unity.txt) de wild1walker y [Mono.Cecil](avisos/licenses/Mono.Cecil.txt) incluyen sus textos MIT. Consulta también [HLSLcc](avisos/licenses/HLSLcc.txt), [Python](avisos/licenses/Python.txt) y [7-Zip](avisos/licenses/7-Zip.txt).
- **Gráficos, entrada y sistema** · [SDL2](avisos/licenses/SDL2.txt), [ARM Mali](avisos/licenses/libMali.txt), [libdrm](avisos/licenses/libdrm2.txt), [glibc](avisos/licenses/glibc.txt) y [libstdc++](avisos/licenses/libstdc++-armhf.txt).
- **Otros avisos del ZIP** · Consulta `tools/windows/dotnet/ThirdPartyNotices.txt` y `console-preparer/CPYTHON-LICENSE.txt`.

[Ver los avisos incluidos](avisos/) · [Volver a los controles](#controles)
