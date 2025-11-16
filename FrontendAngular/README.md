# 🍔 Frontend Angular - Gestión de Productos

Frontend desarrollado en Angular para el sistema CRUD de productos.

## 🚀 Instalación y Ejecución

### Prerrequisitos
- Node.js (versión 18 o superior)
- npm (viene con Node.js)
- Angular CLI

### Pasos para ejecutar

1. **Instalar Angular CLI globalmente** (si no lo tienes):
   ```bash
   npm install -g @angular/cli
   ```

2. **Instalar dependencias**:
   ```bash
   npm install
   ```

3. **Ejecutar el servidor de desarrollo**:
   ```bash
   ng serve
   ```
   O simplemente:
   ```bash
   npm start
   ```

4. **Abrir en el navegador**:
   ```
   http://localhost:4200
   ```

## ⚙️ Configuración

### URL de la API
La URL de la API está configurada en:
```
src/services/producto.service.ts
```

Por defecto apunta a: `http://localhost:5069/api/productos`

Si tu API corre en otro puerto, modifica la variable `apiUrl` en el servicio.

## 📋 Funcionalidades

- ✅ Listar todos los productos
- ✅ Crear nuevos productos
- ✅ Editar productos existentes
- ✅ Eliminar productos
- ✅ Validación de formularios
- ✅ Mensajes de éxito/error
- ✅ Interfaz responsive y moderna
- ✅ Formateo de precios en pesos argentinos

## 🎨 Características

- Diseño moderno y responsive
- Validación de formularios en tiempo real
- Confirmación antes de eliminar
- Indicadores visuales de stock bajo
- Animaciones suaves
- Compatible con móviles y tablets

## 🔧 Estructura del Proyecto

```
FrontendAngular/
├── src/
│   ├── app/
│   │   ├── app.component.ts      # Componente principal
│   │   ├── app.component.html     # Template HTML
│   │   └── app.component.css      # Estilos del componente
│   ├── models/
│   │   └── producto.model.ts      # Modelo de datos
│   ├── services/
│   │   └── producto.service.ts    # Servicio para API
│   ├── styles.css                 # Estilos globales
│   └── main.ts                    # Punto de entrada
├── package.json
├── angular.json
└── tsconfig.json
```

## 🐛 Solución de Problemas

### Error: "Cannot find module '@angular/core'"
```bash
npm install
```

### Error de CORS
Asegúrate de que la API tenga CORS configurado correctamente para permitir `http://localhost:4200`

### La API no responde
1. Verifica que la API esté corriendo en `http://localhost:5069`
2. Verifica la URL en `producto.service.ts`
3. Abre las herramientas de desarrollador (F12) y revisa la consola

## 📝 Notas

- El frontend usa Angular 17 con standalone components
- No requiere módulos tradicionales (usa imports directos)
- Usa Formularios Reactivos para validación
- HTTP Client para comunicación con la API





















