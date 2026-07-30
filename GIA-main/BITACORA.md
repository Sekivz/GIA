# 📝 Bitácora de Desarrollo — N° 1

> **Fecha:** 02 de Julio de 2026  
> **Encargado de Requerimientos:** Sergio Ceballos  
> **Evaluador:** Profesor Edgardo

---

## 📊 Módulos Principales de la Aplicación

### 1. Inventario Centralizado `Núcleo del Sistema - Fases 1, 2 y 3`
Control absoluto y centralizado de los insumos agrícolas para eliminar la dependencia de planillas manuales.
- **CRUD Completo de Productos:** Crear, Leer, Actualizar y Eliminar insumos agrícolas de forma segura.
- **Campos Estrictos del Insumo:**
  - `ID`: Único, autoincremental.
  - `Nombre comercial`: Identificador de mercado.
  - `Categoría`: Estricta (`Semillas`, `Riego`, `Fertilizantes`).
  - `Precio Unitario`: Formato monetario.
  - `Stock Físico`: Cantidad disponible en bodega.
- **Interfaz Dinámica:** Tabla interactiva equipada con tecnologías de búsqueda predictiva en tiempo real y filtrado avanzado por categorías para operadores del Agro.
- **Trazabilidad Total:** Conexión directa de cada producto con su historial de facturas y movimientos logísticos.

### 2. Gestión de Proveedores y Clientes `Módulo CRM Adaptado`
Registro unificado de la cadena de valor, desde el abastecimiento hasta la venta mayorista.
- **CRUD Completo de Contactos Comerciales:** Gestión de proveedores agrícolas (locales e internacionales) y clientes mayoristas.
- **Campos de Registro:** Razón Social/Nombre, RUT, Email corporativo, Teléfono de contacto y Empresa/Fundo de origen.
- **Asociación de Negocios:** Vinculación directa de cada proveedor con los lotes de productos que abastece y las facturas emitidas.

### 3. Control de Abastecimiento y Logística `Tablero Kanban`
Flujo visual interactivo optimizado para el movimiento de carga al Terminal Asoagro.



[ Pendiente ] ──> [ En Ruta (Camión) ] ──> [ Completado (Bodega) ]
└──> [ Cancelado ]



- **Columnas Críticas:**
  - `Pendiente`: Órdenes de compra emitidas a proveedores.
  - `En Progreso / Camión en Ruta`: Productos viajando hacia el Terminal Asoagro.
  - `Completado / En Bodega`: Insumos recibidos, validados físicamente e ingresados al stock central.
  - `Cancelado`: Pedidos rechazados por problemas de calidad o costos.
- **Alertas Temporales:** Registro automatizado de fechas de vencimiento de productos perecederos (semillas, fertilizantes líquidos).
- **Seguridad del Flujo:** Filtrado estricto por usuario autenticado para asignar responsabilidades claras a cada bodeguero o vendedor sobre sus tarjetas Kanban.

### 4. Facturación y Documentos de Compra/Venta
Automatización de la capa financiera para la erradicación de errores humanos de cálculo.
- **Ciclo de Vida Financiero:** Control de estados dinámicos de documentos comerciales: `Borrador`, `Enviada`, `Pagada`, `Vencida`, `Cancelada`.
- **Cálculo Automatizado:** Motor matemático interno en el servidor que computa montos netos, IVA (19%) y totales de forma exacta.
- **Resumen de Caja (Dashboard):** Panel ejecutivo instantáneo con el flujo monetario:
  - Total recaudado.
  - Cuentas pendientes por cobrar (Clientes).
  - Cuentas por pagar (Proveedores).

### 5. Pipeline de Negociación y Adquisiciones `Tratos Comerciales`
Embudo logístico estructurado para compras masivas e importaciones:
1. **Calificación:** Evaluación de cotizaciones de proveedores.
2. **Propuesta / Cotización:** Negociación de precios por volumen.
3. **Negociación Final:** Firma de acuerdos y condiciones de pago.
4. **Cerrado / Adquirido:** Trato finalizado y listo para despacho.
- **Métricas de Inversión:** Visualización del monto financiero proyectado en cada etapa para resguardar el flujo de caja.

### 6. Reports `Analítica Avanzada en Tiempo Real`
- **Dashboard de Control Gerencial:** Panel visual moderno con gráficos interactivos que muestran el estado actual de las tareas logísticas y las facturas vigentes.
- **Valoración de Inventario:** Cálculo automatizado en tiempo real del patrimonio en bodega:
  $$\text{Valor Total} = \text{Precio} \times \text{Stock}$$
- **Métricas Clave (KPIs):**
  - Contador dinámico de contactos activos.
  - Porcentaje de stock crítico bajo el mínimo (**< 40 unidades**).
  - Facturación mensual consolidada.

### 7. Settings `Configuración Global`
- **Administración del Perfil:** Actualización de datos del trabajador y revisión de permisos asignados dentro de la Comercializadora.
- **Preferencias Visuales:** Selector de entorno gráfico adaptable (`Modo Claro` / `Modo Oscuro` / `Sincronizado con el Sistema OS`).
- **Internacionalización (i18n):** Interfaz multiidioma completa (`Español`, `Inglés`, `Portugués`) para negociaciones transfronterizas.

---

## 🔐 Seguridad y Arquitectura de Producción `Enterprise Grade`

> [!IMPORTANT]
> El sistema implementa políticas tecnológicas estrictas para asegurar la integridad de los datos, volviéndolo inmune a las vulnerabilidades típicas de la manipulación manual de archivos.

* **🛡️ Autenticación Blindada (Control de Acceso):** Gestión de sesiones mediante Cookies seguras utilizando directivas de protección avanzada:
    * `httpOnly`: Inmune a ataques de scripts maliciosos (XSS).
    * `secure`: Exige transmisión cifrada a través de HTTPS.
    * `sameSite: lax`: Protección nativa contra falsificación de peticiones en sitios cruzados (CSRF).
* **🔑 Cifrado Criptográfico de Contraseñas:** Almacenamiento seguro de claves de usuario mediante el algoritmo **Bcrypt con 10 rondas de sal**. Las contraseñas nunca se guardan ni viajan en texto plano dentro de la base de datos MySQL.
* **⚙️ Validación de Datos en Capa Doble:** Esquemas de validación estrictos en los endpoints del servidor mediante *Data Annotations* / *Fluent Validation* en **C#**. El sistema rechaza de forma automática inyecciones de datos corruptos, textos vacíos o incoherencias numéricas antes de interactuar con la base de datos.
* **🚦 Filtros de Autorización (Middleware):** Protección de rutas críticas mediante software intermedio. Cualquier intento de saltarse el flujo web escribiendo la URL directamente en el navegador sin autenticación previa bloqueará la petición, redirigiendo inmediatamente al usuario al formulario de *Login*.
* **🌐 Configuración CORS Restringida:** El backend de la aplicación web está configurado para aceptar exclusivamente peticiones y credenciales provenientes del dominio oficial de la empresa, bloqueando accesos no autorizados desde servidores externos o scripts maliciosos.
* **📋 Auditoría y Registro Estructurado (Logging):** Implementación de una bitácora técnica automatizada (**Pino / Serilog**) que registra en un archivo protegido cada acción del sistema:
    - [x] Historial de inicio de sesión de usuarios.
    - [x] Trazabilidad de modificaciones de productos.
    - [x] Diagnósticos de conexión de la base de datos.
    
    *Garantiza una visibilidad operativa completa para las auditorías técnicas del profesor Edgardo.*
