# Manual de usuario — Sistema de Gestión para Taller Mecánico

**Versión del sistema:** 1.0.0

**Equipo de desarrollo:** Sebastian, Samuel y Valeria

---

## Contenido

1. [Introducción](#1-introducción)
2. [Inicio del sistema](#2-inicio-del-sistema)
3. [Tablero de órdenes](#3-tablero-de-órdenes)
4. [Clientes y vehículos](#4-clientes-y-vehículos)
5. [Órdenes de servicio](#5-órdenes-de-servicio)
6. [Catálogo de servicios y refacciones](#6-catálogo-de-servicios-y-refacciones)
7. [Importar el catálogo desde CSV](#7-importar-el-catálogo-desde-csv)
8. [Reportes y corte de caja](#8-reportes-y-corte-de-caja)
9. [Configuración](#9-configuración)
10. [Cambio de idioma](#10-cambio-de-idioma)
11. [Atajos de teclado](#11-atajos-de-teclado)
12. [Mensajes frecuentes y solución de problemas](#12-mensajes-frecuentes-y-solución-de-problemas)

---

## 1. Introducción

Este sistema ayuda al personal del taller a:

- Registrar a los clientes y sus vehículos.
- Agendar órdenes de servicio sin que un técnico tenga dos trabajos a la misma hora.
- Calcular automáticamente el costo de cada orden con sus descuentos, recargos e impuestos.
- Mantener el catálogo de servicios y refacciones, incluso cargándolo desde un archivo de Excel (CSV).
- Consultar las órdenes cerradas, hacer el corte de caja del día y exportarlos.

El sistema funciona en español y en inglés, y se puede cambiar de idioma en cualquier momento.

---

## 2. Inicio del sistema

1. Abra el sistema desde el menú Inicio → **Taller Mecánico** o desde el acceso directo del escritorio. Si todavía no está instalado, siga el [Manual de instalación](manual-instalacion.md). Si trabaja con el código fuente, presione **F5** en Visual Studio.
2. Se abre el **Tablero de órdenes**, que es la pantalla principal.
3. Si el sistema no logra conectarse a la base de datos, muestra un aviso y le ofrece abrir la **Configuración** para revisar la conexión (vea la sección 9).

Para salir use **Archivo → Salir** o **Alt+F4**. El sistema pide confirmación antes de cerrar.

---

## 3. Tablero de órdenes

![Tablero de órdenes](img/01-tablero.png)

El tablero muestra las órdenes de servicio y el detalle de la orden seleccionada.

### 3.1 Partes de la pantalla

| Zona | Para qué sirve |
|---|---|
| **Menú** (Archivo, Módulos, Ayuda) | Acceso a todas las pantallas. **Ayuda → Acerca de** (F1) muestra el nombre del taller, la versión y los autores. |
| **Barra de herramientas** | Botones rápidos: *+ Nueva orden*, *Clientes*, *Catálogo*, *Reportes*, *Actualizar (F5)*, *Configuración* e **Idioma**. |
| **Mostrar** | *Órdenes abiertas (todas las fechas)* o *Agenda del día seleccionado*; en el segundo caso se elige el día en el calendario de al lado. |
| **Filtrar** | Escriba parte del nombre del cliente, las placas, el técnico o el folio; la lista se filtra mientras escribe. **Esc** borra el filtro. |
| **Código de colores** | Explica el color de cada fila (vea 3.2). |
| **Lista de órdenes** | Folio, fecha programada, cliente, vehículo, técnico, tipo de servicio, estatus y total. |
| **Detalle** (derecha) | Datos de la orden seleccionada, conceptos cobrados, importes y botones de acción. |
| **Barra de estado** (abajo) | Nombre del taller, número de órdenes mostradas y abiertas, y la hora. |

### 3.2 Código de colores

| Color | Significado |
|---|---|
| **Retrasada** | Ya pasó la hora de inicio y no ha comenzado, o ya pasó la hora de fin y sigue en proceso. |
| **Express** | Servicio urgente. |
| **En proceso** | El técnico está trabajando en el vehículo. |
| **Inicia en < 1 h** | Empieza en menos de una hora. |
| **Programada** | Pendiente, con tiempo de sobra. |
| **Finalizada** | Trabajo terminado y cobrado. |
| **Cancelada** | Orden cancelada. |

Los colores se actualizan solos cada 30 segundos.

### 3.3 Acciones sobre una orden

Seleccione la orden en la lista y use los botones del detalle:

| Botón | Qué hace |
|---|---|
| **Editar** | Abre la orden (también con doble clic o **Enter**). |
| **Iniciar** | Cambia la orden a *En proceso*. |
| **Finalizar** | Cierra la orden como *Finalizada*. Pide confirmación porque después ya no puede editarse. |
| **Cancelar orden** | Marca la orden como *Cancelada*. Pide confirmación; no se puede deshacer. |

Los botones se habilitan solo cuando la acción es válida para el estatus actual.

---

## 4. Clientes y vehículos

Abra **Módulos → Clientes y vehículos** (**Ctrl+K**) o el botón *Clientes*.

![Clientes y vehículos](img/03-clientes.png)

### 4.1 Buscar un cliente

Escriba en **Buscar** el nombre, teléfono, correo o las placas de alguno de sus vehículos; la lista se actualiza mientras escribe. Marque **Incluir dados de baja** para ver también a los clientes inactivos. Con la flecha **↓** pasa de la búsqueda a la lista.

### 4.2 Registrar o modificar un cliente

1. Para un cliente nuevo, presione **Nuevo cliente** (**Ctrl+N**). Para modificar uno, selecciónelo en la lista.
2. Capture los datos:

| Campo | Regla |
|---|---|
| Nombre completo | Obligatorio, de 3 a 120 caracteres. |
| Teléfono | Obligatorio, 10 dígitos; el campo solo acepta números. No puede repetirse con otro cliente activo. |
| Correo | Opcional; si lo captura debe ser válido (por ejemplo `nombre@correo.com`). |
| Domicilio | Opcional, hasta 200 caracteres. |
| Cliente con membresía | Si se marca, el cliente recibe el descuento por membresía en sus órdenes. |

3. Presione **Guardar** (**Ctrl+S**). Si algún dato es incorrecto, el sistema muestra la lista de lo que hay que corregir.
4. **Deshacer cambios** regresa a los datos guardados. Si intenta cerrar con cambios sin guardar, el sistema le pregunta si desea descartarlos.

### 4.3 Dar de baja un cliente

Seleccione al cliente y presione **Dar de baja**. Después de confirmar, el cliente y todos sus vehículos quedan inactivos. No se borran: sus órdenes anteriores se conservan en el historial.

### 4.4 Vehículos del cliente

En **Vehículos del cliente** se ven los vehículos del cliente seleccionado.

- **Agregar vehículo** o **Editar vehículo** (o doble clic sobre el vehículo) abre esta ventana:

![Vehículo](img/04-vehiculo.png)

| Campo | Regla |
|---|---|
| Placas | De 5 a 10 caracteres: letras, números o guion. No pueden repetirse con otro vehículo activo. |
| Marca y Modelo | Obligatorios. |
| Año | Entre 1950 y el año siguiente al actual. |
| VIN | Opcional; si lo captura, 17 caracteres sin las letras I, O ni Q. |
| Color | Opcional. |

- **Baja de vehículo** lo marca como inactivo después de confirmar.

---

## 5. Órdenes de servicio

Para crear una orden use **+ Nueva orden** (**Ctrl+N**) en el tablero. Para modificarla, selecciónela y presione **Editar**.

![Orden de servicio](img/05-orden-servicio.png)

### 5.1 Datos de la orden

1. **Cliente:** elija al cliente; la lista de **Vehículo** muestra solo los suyos.
2. **Técnico** y **Tipo de servicio:**
   - *Estándar:* servicio normal; puede tener descuento por volumen de refacciones y por membresía.
   - *Urgente / Express:* lleva un recargo por prioridad y otro adicional si se agenda fuera del horario del taller.
   - *Con garantía:* la garantía cubre la mano de obra y parte de las refacciones.
3. **Fecha**, **Hora de inicio** y **Duración (min):** el sistema muestra a qué hora **Termina**.
4. Debajo aparece al momento si el técnico está libre (**✔ Técnico disponible en ese horario**) o con qué orden se encima.
5. **Estatus:** una orden nueva siempre empieza como *Pendiente*. Al editar una orden, la lista solo ofrece los cambios permitidos; también puede usar los botones del tablero.
6. **Diagnóstico:** describa la falla (mínimo 5 caracteres).

### 5.2 Servicios y refacciones

1. En **Concepto** elija un servicio o refacción del catálogo y escriba la **Cantidad**.
2. Presione **Agregar** (o **Enter**). Si agrega el mismo concepto dos veces, se suma la cantidad.
3. Para quitar un renglón, selecciónelo y presione **Quitar** (o **Supr**). La cantidad también puede cambiarse directamente en la tabla.

### 5.3 Cálculo del costo

El recuadro **Cálculo del costo** se actualiza solo con cada cambio y muestra subtotal, descuentos, recargos, impuestos y **TOTAL**. En **Reglas aplicadas** se explica de dónde sale cada descuento o recargo, por ejemplo "Recargo express (25 %)" o "Descuento por membresía (10 %)". Los porcentajes se ajustan en **Configuración → Reglas de cálculo**.

### 5.4 Guardar

Presione **Guardar orden** (**Ctrl+S**). Antes de guardar el sistema revisa que:

- Haya cliente, vehículo, técnico, diagnóstico y al menos un concepto.
- La hora de fin sea posterior a la de inicio, y una orden nueva no quede en el pasado.
- El horario esté dentro del horario del taller (solo *Express* puede salir de él).
- El técnico no tenga otra orden en ese horario.

Al guardar, el tablero se actualiza automáticamente. Las órdenes finalizadas o canceladas se abren solo para consulta.

---

## 6. Catálogo de servicios y refacciones

Abra **Módulos → Catálogo de servicios y refacciones** (**Ctrl+U**).

![Catálogo](img/06-catalogo.png)

Muestra todos los servicios (mano de obra) y refacciones con su código, descripción, tipo, precio unitario, existencia y fecha de actualización. Escriba en **Buscar** parte del código o la descripción para filtrar.

Para dar de alta conceptos nuevos o actualizar precios de forma masiva use **Importar CSV...** (**Ctrl+I**).

---

## 7. Importar el catálogo desde CSV

### 7.1 Preparar el archivo

El archivo puede crearse en Excel y guardarse como **CSV**. Debe tener estas columnas (los encabezados pueden estar en español o inglés y en cualquier orden):

| Columna | Ejemplo | Regla |
|---|---|---|
| Codigo | `REF-FACE` | Letras, números y guiones. |
| Descripcion | `Filtro de aceite` | Obligatoria; máximo 200 caracteres. |
| Tipo | `Refacción` o `Servicio` | Obligatorio. |
| Precio | `145.50`, `$145.50` o `"1,320.00"` | Entre 0 y 999,999.99. |
| Existencia | `60` | Número entero; si se deja vacía se toma como 0. |

### 7.2 Pasos

1. En el catálogo presione **Importar CSV...** y luego **Seleccionar archivo...**.
2. El sistema revisa el archivo sin modificar nada todavía y muestra un resumen: líneas leídas, nuevos, a actualizar, sin cambios, errores y advertencias.
3. La pestaña **Previsualización** muestra cada fila válida con su precio actual y la **Acción** que se hará: *Nuevo*, *Actualizar* o *Sin cambios*.

![Previsualización de la importación](img/07-importar-csv.png)

4. La pestaña **Bitácora de errores** indica en qué línea está cada problema. Las filas con *Error* se omiten; las *Advertencias* sí se importan.

![Bitácora de errores](img/08-importar-bitacora.png)

5. Presione **Sincronizar con la base de datos**. Si había errores, el sistema avisa cuántas filas se omitirán y pide confirmación. Los cambios se guardan todos juntos: si algo falla, no se guarda ninguno.

---

## 8. Reportes y corte de caja

Abra **Módulos → Reportes y exportación** (**Ctrl+R**).

### 8.1 Órdenes cerradas

1. Elija **Órdenes cerradas**.
2. Indique el rango de fechas **Desde** y **Hasta**.
3. Presione **Generar**. Abajo se muestra el número de órdenes y el total cobrado.

![Órdenes cerradas](img/09-reporte-cerradas.png)

### 8.2 Corte de caja del día

1. Elija **Corte de caja del día** y seleccione el **Día**.
2. Presione **Generar**. Se muestra lo cobrado ese día agrupado por tipo de servicio, con subtotal, descuentos, recargos, impuestos y total.

![Corte de caja](img/10-corte-caja.png)

### 8.3 Exportar

Presione **Exportar a CSV...**, elija dónde guardar el archivo y ábralo con Excel. Los acentos se ven correctamente y los encabezados quedan en el idioma que esté usando.

---

## 9. Configuración

Abra **Archivo → Configuración...** (**Ctrl+,**) o el botón *Configuración*. Los cambios se guardan en el archivo `appsettings.json` al presionar **Guardar en appsettings.json**.

### 9.1 Negocio

![Configuración del negocio](img/11-configuracion.png)

| Campo | Descripción |
|---|---|
| Nombre comercial | Aparece en el título de la ventana, en la barra de estado y en *Acerca de*. |
| Impuesto (%) | Impuesto que se aplica a las órdenes (16 % por defecto). |
| Hora de apertura y de cierre | Horario en el que se pueden agendar órdenes. |
| Moneda | Código de 3 letras, por ejemplo MXN. |
| Idioma por defecto | Idioma con el que abre el sistema. |
| Duración predeterminada (min) | Duración inicial de una orden nueva (entre 15 y 600). |

### 9.2 Reglas de cálculo

![Reglas de cálculo](img/12-configuracion-reglas.png)

Aquí se ajustan los porcentajes del cálculo de costos: recargo express, recargo fuera de horario, descuento por membresía, cobertura de garantía en mano de obra y refacciones, tope de descuento acumulado y los **descuentos escalonados por volumen** (desde cuántas piezas de refacciones y qué descuento). Todos los porcentajes van de 0 a 100.

### 9.3 Base de datos

![Base de datos](img/13-configuracion-bd.png)

Contiene la **cadena de conexión** a SQL Server. Use **Probar conexión** antes de guardar para confirmar que es correcta. También muestra en qué carpeta está el archivo de configuración.

---

## 10. Cambio de idioma

En la esquina superior derecha del tablero elija **Idioma: Español** o **English**. Todas las ventanas abiertas cambian en ese momento, sin reiniciar: menús, botones, columnas, estatus, mensajes, fechas y moneda.

![Tablero en inglés](img/02-tablero-ingles.png)

El idioma con el que arranca el sistema se define en **Configuración → Negocio → Idioma por defecto**.

---

## 11. Atajos de teclado

| Dónde | Atajo | Acción |
|---|---|---|
| Tablero | **Ctrl+N** | Nueva orden de servicio |
| Tablero | **Ctrl+K** | Clientes y vehículos |
| Tablero | **Ctrl+U** | Catálogo |
| Tablero | **Ctrl+R** | Reportes |
| Tablero | **Ctrl+,** | Configuración |
| Tablero | **F5** | Actualizar la lista de órdenes |
| Tablero | **Ctrl+F** | Ir al filtro |
| Tablero | **Esc** | Borrar el filtro |
| Tablero | **Enter** o doble clic | Abrir la orden seleccionada |
| Tablero | **F1** | Acerca de |
| Tablero | **Alt+F4** | Salir |
| Clientes | **Ctrl+N** | Nuevo cliente |
| Clientes | **Ctrl+S** | Guardar cliente |
| Clientes | **Ctrl+F** | Ir a la búsqueda |
| Clientes | **Esc** | Cerrar la ventana |
| Orden | **Ctrl+S** | Guardar orden |
| Orden | **Enter** (en Concepto o Cantidad) | Agregar el concepto |
| Orden | **Supr** | Quitar el renglón seleccionado |
| Catálogo | **Ctrl+I** | Importar CSV |
| Catálogo | **Esc** | Cerrar la ventana |

Además, las letras subrayadas en las etiquetas y botones permiten saltar a ese campo con **Alt** + la letra.

---

## 12. Mensajes frecuentes y solución de problemas

| Mensaje o situación | Qué hacer |
|---|---|
| *No se pudo conectar a SQL Server* | Verifique que el servicio de SQL Server esté encendido. Acepte abrir la configuración, revise la cadena de conexión en **Base de datos** y use **Probar conexión**. |
| *El archivo appsettings.json no se pudo leer correctamente; se usaron valores predeterminados* | El archivo de configuración estaba dañado. El sistema guardó una copia como `appsettings.json.bak` y siguió con los valores de fábrica. Revise y guarde de nuevo la configuración. |
| *El técnico ya tiene la orden #… de … a …* | El horario se encima con otra orden de ese técnico. Cambie la hora, la duración o el técnico. |
| *El horario debe estar entre … y …* | La orden queda fuera del horario del taller. Ajuste la hora o use el tipo de servicio *Express*. |
| *No se puede agendar una orden nueva en el pasado* | Elija una fecha y hora posteriores a la actual. |
| *Ya existe otro cliente activo con ese teléfono* | El teléfono ya está registrado. Busque al cliente existente en lugar de crear uno nuevo. |
| *Esas placas ya están registradas en otro vehículo activo* | Revise las placas o dé de baja el vehículo anterior. |
| *No se permite cambiar de … a …* | Las órdenes finalizadas o canceladas ya no pueden cambiar de estatus. |
| La importación CSV muestra errores | Revise la pestaña **Bitácora de errores**: indica la línea y el problema. Corrija el archivo y vuelva a seleccionarlo, o sincronice solo las filas válidas. |
