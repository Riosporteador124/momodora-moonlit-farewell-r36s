# Momodora Moonlit Farewell · R36S Max

![Dani · Momodora Moonlight Farewell · R36S Port](portada.webp)

**Adaptador de Dani · R9** · [Código del adaptador](src/) · [SHA-256 del ZIP](SHA256SUMS.txt)

> Necesitas tu propia copia del juego. Conserva los originales y una copia de tus partidas en el PC antes de preparar o actualizar el port.

**[Descargar momodora-moonlit-farewell-r36s.zip](https://github.com/Riosporteador124/momodora-moonlit-farewell-r36s/releases/download/r36s-2026-12-27/momodora-moonlit-farewell-r36s.zip)** · [Lanzamientos](https://github.com/Riosporteador124/momodora-moonlit-farewell-r36s/releases)

Momodora Moonlit Farewell, compilación de PC 17222096 para Windows x64 con Unity 2019.4.18f1 y Mono. Se comprueba la revisión de los archivos por SHA-256. El adaptador no incluye el juego ni partidas.

## Requisitos

Consola Linux AArch64 con ejecución ARMv7, OpenGL ES 3 y texturas ASTC. El perfil está preparado para la R36S Max. La R36S estándar y otros sistemas requieren verificación en el dispositivo.

## Bibliotecas incluidas

En el perfil RK3326 con Linux 4.4, KMSDRM y Mali-G31 r13p0 compatible, el juego usa su propio cargador ARMhf, SDL2, EGL, GLES, GBM, libdrm y libstdc++. La selección solo afecta al proceso del juego. Los demás perfiles conservan los gráficos del firmware. El registro reports/ports.log indica la selección en MOMODORAMF_GRAPHICS.

## Instalación

1. Extrae Momodora Moonlit Farewell.sh y la carpeta momodoramf en Ports.
2. Copia MomodoraMoonlitFarewell_Data y MonoBleedingEdge desde tu juego de Windows a momodoramf/gamedata. Mantén esos nombres. No se necesita el ejecutable ni los complementos de Windows.
3. Para la conversión reserva 6 GiB libres además del original. El módulo ARM se obtiene del sitio oficial de Unity. Para trabajar sin conexión, añade UnitySetup-Android-Support-for-Editor-2019.4.18f1.exe en gamedata.
4. La primera apertura desde Ports muestra el progreso. Select + Start cancela la preparación. Vuelve a abrir el juego para reutilizar las etapas terminadas. Los siguientes arranques reutilizan los datos preparados.
5. También puedes ejecutar Preparar en Windows.cmd dentro de momodoramf y copiar el resultado y el lanzador a Ports. Es la opción recomendada si te queda poco espacio en la consola.
6. Conserva saves al actualizar. Los registros están en reports. El adaptador funciona sin los servicios de Steam y sin vibración.

## Controles con el mapa predeterminado de la R36S

La cruceta y la palanca izquierda mueven al personaje. El botón inferior confirma y salta. El derecho cancela y esquiva. El izquierdo ataca y el superior usa objetos. Arriba permite interactuar. R1 dispara a distancia y R2 permite correr. Start abre la pausa. Select abre el mapa. R3 muestra u oculta los FPS medidos junto al límite. El contador empieza oculto. Select + Start sale al menú.

Esta revisión desactiva la capa de posprocesado de PC por un fallo del efecto de resplandor en la GPU de la Max. El brillo, las viñetas y otros efectos de cámara pueden diferir de Windows. El perfil de imagen usa 640 × 480 con un área de juego de 640 × 360. El menú conserva los degradados originales sobre fondo oscuro y omite las partículas de los aros para evitar el recuadro blanco. La preparación en la propia consola y las zonas posteriores del juego todavía requieren pruebas.

## Código del adaptador

[Ver el lanzador](src/Momodora%20Moonlit%20Farewell.sh) · [Explorar los scripts y la configuración](src/)

La carpeta `src/` contiene los scripts del adaptador. Para instalarlo necesitas el ZIP completo con los binarios y las bibliotecas de ejecución.
