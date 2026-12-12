# Manual de instalación — Sistema de Gestión para Taller Mecánico

**Versión del sistema:** 1.0.0

**Equipo de desarrollo:** Sebastian, Samuel y Valeria

**Repositorio:** <https://github.com/Sebastian-VSS/Proyecto-Final-Java>

---

## Contenido

1. [Introducción](#1-introducción)
2. [Requisitos del equipo](#2-requisitos-del-equipo)
3. [Instalar SQL Server Express](#3-instalar-sql-server-express)
4. [Instalar el sistema](#4-instalar-el-sistema)
5. [Primer inicio](#5-primer-inicio)
6. [Cambiar el servidor de base de datos](#6-cambiar-el-servidor-de-base-de-datos)
7. [Crear la base de datos manualmente](#7-crear-la-base-de-datos-manualmente)
8. [Actualizar a una versión nueva](#8-actualizar-a-una-versión-nueva)
9. [Desinstalar](#9-desinstalar)
10. [Solución de problemas](#10-solución-de-problemas)
11. [Generar el instalador](#11-generar-el-instalador)

---

## 1. Introducción

Este manual explica cómo instalar el Sistema de Gestión para Taller Mecánico en un equipo con Windows, cómo dejar lista su base de datos y cómo desinstalarlo. La última sección está dirigida a los desarrolladores que necesitan volver a generar el instalador.

El instalador se entrega dentro de un archivo **.ZIP** con dos archivos:

| Archivo | Contenido |
|---|---|
| `TallerMecanico-Setup-1.0.0.exe` | Instalador del sistema. Incluye .NET, así que el equipo no necesita tenerlo instalado. |
| `LEEME.txt` | Resumen de requisitos y pasos de instalación. |

### 1.1 Qué se instala y dónde

| Elemento | Ubicación |
|---|---|
| Programa (con .NET incluido) | `C:\Program Files\TallerMecanico` si se instala para todos los usuarios, o `%LocalAppData%\Programs\TallerMecanico` si se instala solo para el usuario actual. |
| Configuración (`appsettings.json`) | En la carpeta del programa. Cuando el programa está en *Archivos de programa*, que es una carpeta protegida, la primera vez que se abre copia la configuración a `%LocalAppData%\TallerMecanico` y desde entonces usa esa copia. |
| Script de la base de datos | Carpeta `database` del programa: `TallerMecanicoDB.sql` y `crear-base-datos.ps1`. |
| Archivo CSV de ejemplo | Carpeta `Samples` del programa, para probar la importación del catálogo. |
| Accesos directos | Menú Inicio → **Taller Mecánico** y, si se elige, en el escritorio. |
| Base de datos | `TallerMecanicoDB`, en el servidor de SQL Server que se elija durante la instalación. |

---

## 2. Requisitos del equipo

| Requisito | Detalle |
|---|---|
| Sistema operativo | Windows 10 u 11 de 64 bits. |
| Espacio en disco | Al menos 120 MB para el sistema, más el espacio que ocupe SQL Server. |
| SQL Server | SQL Server 2019 o posterior. La edición **Express**, que es gratuita, es suficiente; **LocalDB** también funciona. |
| .NET | No es necesario instalarlo: el instalador ya lo incluye. |
| Permisos | Para instalar *para todos los usuarios* se necesita una cuenta de administrador. Para crear la base de datos, el usuario de Windows debe poder crear bases de datos en SQL Server; quien instaló SQL Server Express tiene ese permiso. |

---

## 3. Instalar SQL Server Express

Si el equipo ya tiene SQL Server, omita esta sección: el instalador del sistema lo detecta y lo sugiere. Para saber si está instalado, abra el menú Inicio, escriba **Servicios** y busque un servicio llamado **SQL Server (SQLEXPRESS)** o **SQL Server (MSSQLSERVER)**.

1. Descargue **SQL Server Express** desde la página oficial de Microsoft: <https://www.microsoft.com/sql-server/sql-server-downloads>.
2. Ejecute el archivo descargado y elija el tipo de instalación **Básica**.
3. Acepte los términos de licencia y la carpeta propuesta.
4. Al terminar, el asistente muestra el nombre de la instancia, normalmente `SQLEXPRESS`. Ese es el servidor que usará el sistema: `.\SQLEXPRESS`.

No necesita instalar SQL Server Management Studio para usar el sistema.

---

## 4. Instalar el sistema

### 4.1 Extraer el .ZIP

Haga clic derecho sobre el archivo `.ZIP` → **Extraer todo** → **Extraer**. No ejecute el instalador desde dentro del .ZIP sin extraerlo.

### 4.2 Ejecutar el instalador

Haga doble clic en `TallerMecanico-Setup-1.0.0.exe`.

Si Windows muestra el aviso **"Windows protegió su PC"** (SmartScreen), haga clic en **Más información** y después en **Ejecutar de todas formas**. El aviso aparece porque el instalador no tiene firma digital, no porque tenga un problema.

### 4.3 Elegir el modo de instalación

El instalador pregunta para quién se instala el sistema:

| Opción | Qué hace |
|---|---|
| **Instalar para todos los usuarios (recomendado)** | Instala en `C:\Program Files\TallerMecanico`. Windows pide permiso de administrador (aviso de Control de cuentas de usuario). |
| **Instalar para mí solamente** | Instala en `%LocalAppData%\Programs\TallerMecanico` sin pedir permisos de administrador. Solo el usuario actual verá el sistema. |

Si el sistema ya estaba instalado, el instalador usa el mismo modo de la vez anterior y no hace esta pregunta. Las capturas de este manual se tomaron con la opción *Instalar para mí solamente*; las páginas son iguales en ambos modos, solo cambia la carpeta.

### 4.4 Información

![Información previa a la instalación](img/inst-02-informacion.png)

Resume los requisitos y lo que hará el instalador. Haga clic en **Siguiente**.

### 4.5 Carpeta de destino

![Selección de la carpeta de destino](img/inst-03-carpeta.png)

Se recomienda dejar la carpeta propuesta. Para usar otra, haga clic en **Examinar**. Haga clic en **Siguiente**.

### 4.6 Base de datos

![Página de la base de datos](img/inst-04-base-datos.png)

En esta página se indica dónde guardará el sistema su información.

1. **Servidor de SQL Server.** El instalador sugiere el servidor que detectó en el equipo; al pie de la página aparece la lista de todos los que encontró. Los formatos más comunes son:

| Servidor | Cuándo usarlo |
|---|---|
| `.\SQLEXPRESS` | SQL Server Express instalado con sus valores predeterminados (el caso más común). |
| `.` | Instancia predeterminada de SQL Server (ediciones Developer o Standard). |
| `(localdb)\MSSQLLocalDB` | SQL Server LocalDB, que se instala con Visual Studio. |
| `NOMBRE-PC\SQLEXPRESS` | SQL Server en otro equipo de la red. El usuario de Windows debe tener acceso a ese servidor. |

2. **Crear la base de datos TallerMecanicoDB con datos de ejemplo.** Déjela marcada en una instalación nueva: el instalador crea la base de datos con clientes, vehículos, técnicos, catálogo y órdenes de ejemplo para empezar a usar el sistema de inmediato. Si la base de datos **ya existe** en ese servidor, el instalador **la conserva sin cambios**: nunca borra datos.

Si al pie aparece *"No se detectó SQL Server en este equipo"*, puede continuar: el sistema se instala de todos modos y la base de datos se crea después (sección 7).

Haga clic en **Siguiente**.

### 4.7 Tareas adicionales

![Tareas adicionales](img/inst-05-tareas.png)

Marque **Crear un acceso directo en el escritorio** si lo desea. Haga clic en **Siguiente**.

### 4.8 Listo para instalar

![Resumen antes de instalar](img/inst-06-listo.png)

Revise la carpeta, el servidor y las tareas. Para corregir algo use **Atrás**; si todo es correcto, haga clic en **Instalar**.

### 4.9 Resultado de la base de datos

Después de copiar los archivos, el instalador configura el servidor elegido y, si se pidió, crea la base de datos. Al terminar muestra uno de estos mensajes:

![Mensaje cuando la base de datos ya existía](img/inst-07-mensaje-bd.png)

| Mensaje | Qué significa |
|---|---|
| *La base de datos TallerMecanicoDB se creó en … con datos de ejemplo.* | Todo quedó listo. |
| *La base de datos TallerMecanicoDB ya existía en … Se conservó sin cambios.* | Es lo normal al reinstalar: el sistema usará la información que ya tenía. |
| *No se pudo conectar al servidor …* | El sistema quedó instalado, pero SQL Server no respondió. Vea la sección 10. |
| *No se pudo crear la base de datos en …* | El sistema quedó instalado. El mensaje incluye el detalle del error, que también queda en `database\instalacion-bd.log`. Vea la sección 10. |

Haga clic en **Aceptar**.

### 4.10 Finalizar

![Instalación completada](img/inst-08-finalizado.png)

Con la casilla **Ejecutar Taller Mecánico** marcada, el sistema se abre al hacer clic en **Finalizar**.

---

## 5. Primer inicio

Abra el sistema desde el menú Inicio → **Taller Mecánico**, o desde el acceso directo del escritorio. Se abre el **Tablero de órdenes**:

![Sistema instalado en su primer inicio](img/inst-09-primer-inicio.png)

Con la base de datos de ejemplo, el sistema tiene 8 clientes, 10 órdenes de servicio y 20 conceptos en el catálogo. Para comprobar la instalación:

1. Abra **Ayuda → Acerca de**. Debe indicar la versión **1.0.0** y la ruta del archivo de configuración que está usando.
2. Abra **Configuración** y escriba el nombre de su taller, la tasa de impuesto y el horario de atención.

El uso de cada pantalla se explica en el [Manual de usuario](manual-usuario.md).

---

## 6. Cambiar el servidor de base de datos

Si cambió de servidor o lo escribió mal durante la instalación:

1. Abra **Configuración → Base de datos**.
2. En la cadena de conexión cambie el valor de `Server=`. Por ejemplo, para LocalDB:

```text
Server=(localdb)\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;TrustServerCertificate=True
```

3. Haga clic en **Probar conexión** y, si es correcta, en **Guardar en appsettings.json**.

Si el sistema no puede abrir la pantalla de configuración, edite con el Bloc de notas el archivo `appsettings.json` cuya ruta muestra **Ayuda → Acerca de**. En ese archivo la diagonal invertida se escribe doble: `"Server=.\\SQLEXPRESS;..."`.

---

## 7. Crear la base de datos manualmente

Use esta sección si instaló SQL Server después que el sistema, si desmarcó la casilla de la base de datos o si la creación falló.

### 7.1 Con el script incluido (recomendado)

Abra **PowerShell**, entre a la carpeta `database` del sistema y ejecute el script, indicando el servidor:

```powershell
cd "C:\Program Files\TallerMecanico\database"
powershell -ExecutionPolicy Bypass -File .\crear-base-datos.ps1 -Servidor ".\SQLEXPRESS" -Script .\TallerMecanicoDB.sql
```

Si instaló *solo para usted*, la carpeta es `%LocalAppData%\Programs\TallerMecanico\database`. Es el mismo script que usa el instalador: si la base de datos ya existe, no la modifica.

### 7.2 Con sqlcmd o SQL Server Management Studio

```powershell
sqlcmd -S .\SQLEXPRESS -E -i TallerMecanicoDB.sql
```

En SQL Server Management Studio, abra `TallerMecanicoDB.sql` y presione **F5**.

> **Advertencia:** ejecutado de esta forma, el script **borra la base de datos si ya existe** y la vuelve a crear con los datos de ejemplo. Sirve para reiniciar una demostración, pero se pierde toda la información capturada.

---

## 8. Actualizar a una versión nueva

Ejecute el instalador de la versión nueva sin desinstalar la anterior. El instalador:

- Usa la misma carpeta y el mismo modo de instalación.
- Cierra el sistema si está abierto.
- Conserva la configuración (`appsettings.json`) y la base de datos.

---

## 9. Desinstalar

1. Abra **Configuración de Windows → Aplicaciones → Aplicaciones instaladas**.
2. Busque **Sistema de Gestión para Taller Mecánico**, haga clic en **⋯** y elija **Desinstalar**. También puede usar el menú Inicio → carpeta **Taller Mecánico** → **Desinstalar Taller Mecánico**.
3. Confirme con **Sí**:

![Confirmación de la desinstalación](img/inst-10-desinstalar.png)

4. Al terminar, haga clic en **Aceptar**:

![Desinstalación terminada](img/inst-11-desinstalado.png)

Se eliminan la carpeta del programa y los accesos directos. **No se eliminan**:

- La base de datos `TallerMecanicoDB`, para no perder información. Si ya no la necesita, bórrela desde SQL Server Management Studio o con:

```powershell
sqlcmd -S .\SQLEXPRESS -E -Q "DROP DATABASE TallerMecanicoDB"
```

- La copia de la configuración en `%LocalAppData%\TallerMecanico`, si existe. Puede borrar esa carpeta.

---

## 10. Solución de problemas

| Problema | Causa probable | Solución |
|---|---|---|
| Windows muestra "Windows protegió su PC". | El instalador no tiene firma digital. | **Más información → Ejecutar de todas formas**. |
| El instalador indica que solo puede instalarse en otra arquitectura. | El equipo tiene Windows de 32 bits. | El sistema requiere Windows de 64 bits. |
| La página de la base de datos dice *"No se detectó SQL Server"*. | SQL Server no está instalado. | Instálelo (sección 3) y cree la base de datos (sección 7), o vuelva a ejecutar el instalador. |
| *No se pudo conectar al servidor*. | El servicio de SQL Server está detenido o el nombre del servidor es incorrecto. | Abra **Servicios**, busque **SQL Server (SQLEXPRESS)** e inícielo. Compare el nombre con la lista de servidores detectados. Después cree la base de datos (sección 7). |
| *No se pudo crear la base de datos* con un error de permisos. | El usuario de Windows no puede crear bases de datos en ese servidor. | Cree la base de datos con el usuario que instaló SQL Server, o pida que le asignen el rol **dbcreator**. |
| *No se pudo crear la base de datos* sin detalle. | Una política del equipo impide ejecutar PowerShell (común en equipos escolares o de empresa). | Cree la base de datos con sqlcmd o SQL Server Management Studio (sección 7.2). |
| Al abrir el sistema aparece un aviso de conexión a la base de datos. | El servidor configurado no responde o la base de datos no existe. | Revise el servidor (sección 6) y que la base de datos exista (sección 7). |
| Todas las órdenes del tablero aparecen como *Retrasada*. | Las fechas de ejemplo se calculan a partir del día en que se creó la base de datos. | Es normal si la base se creó otro día. Para reiniciar los datos de ejemplo, ejecute el script como en la sección 7.2 (borra los datos capturados). |
| Después de desinstalar quedó la carpeta del programa. | El sistema creó archivos que no venían en el instalador. | Borre la carpeta manualmente. |

---

## 11. Generar el instalador

Esta sección es para los desarrolladores que necesitan volver a generar el instalador a partir del código fuente.

### 11.1 Requisitos

- SDK de .NET 10 (el mismo con el que se compila el proyecto).
- **Inno Setup 6**, que es gratuito:

```powershell
winget install JRSoftware.InnoSetup
```

### 11.2 Generar

En la raíz del repositorio:

```powershell
powershell -ExecutionPolicy Bypass -File installer\construir-instalador.ps1
```

El script hace tres pasos:

1. Publica la aplicación en modo *Release*, autocontenida para Windows x64 (`dotnet publish -r win-x64 --self-contained`), en `installer\publish`. Al incluir .NET, el equipo donde se instale no necesita tenerlo.
2. Compila `installer\TallerMecanico.iss` con Inno Setup y genera `installer\Output\TallerMecanico-Setup-<versión>.exe`.
3. Empaqueta el instalador y `LEEME.txt` en `installer\Output\TallerMecanico-Instalador-<versión>.zip`, que es el archivo de entrega.

La versión se toma de la propiedad `<Version>` de `src/TallerMecanico.UI/TallerMecanico.UI.csproj`, la misma que muestra **Ayuda → Acerca de**. Las carpetas `publish` y `Output` no se suben al repositorio.

### 11.3 Archivos del instalador

| Archivo | Función |
|---|---|
| `installer/TallerMecanico.iss` | Script de Inno Setup: archivos, accesos directos, idiomas (español e inglés), página de la base de datos y lógica posterior a la instalación. |
| `installer/crear-base-datos.ps1` | Crea `TallerMecanicoDB` con `database/TallerMecanicoDB.sql` solo si no existe. Usa `System.Data.SqlClient`, que viene con Windows, así que no requiere sqlcmd. |
| `installer/construir-instalador.ps1` | Publica la aplicación, compila el instalador y arma el .ZIP. |
| `installer/requisitos.es.txt`, `requisitos.en.txt` | Texto de la página de información, en cada idioma. |
| `installer/LEEME.txt` | Instrucciones que acompañan al instalador dentro del .ZIP. |
| `installer/imagenes/` | Imágenes del asistente, generadas a partir del ícono de la aplicación. |

### 11.4 Funcionamiento de la página de la base de datos

- **Detección de servidores.** Lee del registro las instancias de SQL Server (`HKLM\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL`) y si LocalDB está instalado. Sugiere `.\SQLEXPRESS` si existe; si no, la primera instancia encontrada.
- **Configuración.** Al terminar de copiar los archivos, reemplaza solo el valor de `Server=` en la cadena de conexión de `appsettings.json` y conserva el archivo en UTF-8 sin alterar los demás valores.
- **Creación de la base de datos.** Ejecuta `crear-base-datos.ps1`, que divide el script en lotes (separados por `GO`) y los ejecuta en orden. Si un lote falla, elimina la base de datos incompleta que acaba de crear. El instalador muestra un mensaje distinto según el código de salida del script:

| Código | Significado |
|---|---|
| 0 | La base de datos se creó. |
| 1 | Error al ejecutar el script. |
| 2 | No se pudo conectar al servidor. |
| 3 | La base de datos ya existía y no se tocó. |
| 4 | No se encontró el script SQL. |

### 11.5 Instalación desatendida

Para probar el instalador sin el asistente (por ejemplo, en una máquina virtual):

```powershell
.\TallerMecanico-Setup-1.0.0.exe /VERYSILENT /SUPPRESSMSGBOXES /CURRENTUSER /SERVIDOR="(localdb)\MSSQLLocalDB"
```

| Parámetro | Efecto |
|---|---|
| `/CURRENTUSER` o `/ALLUSERS` | Elige el modo de instalación sin preguntar. |
| `/SERVIDOR="…"` | Servidor de SQL Server que se configura. |
| `/CREARBD=0` | No crea la base de datos. |
| `/DIR="…"` | Carpeta de instalación. |
| `/LOG="…"` | Guarda una bitácora detallada de la instalación. |
