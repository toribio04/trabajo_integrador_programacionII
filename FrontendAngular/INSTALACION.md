# 📦 Guía de Instalación - Frontend Angular

## 🚀 Pasos para Ejecutar el Frontend

### Paso 1: Verificar Node.js
Abre PowerShell y verifica que tengas Node.js instalado:
```powershell
node --version
npm --version
```

Si no tienes Node.js, descárgalo de: https://nodejs.org/

### Paso 2: Instalar Angular CLI
```powershell
npm install -g @angular/cli
```

### Paso 3: Navegar a la carpeta del Frontend
```powershell
cd FrontendAngular
```

### Paso 4: Instalar Dependencias
```powershell
npm install
```

Esto puede tardar unos minutos la primera vez.

### Paso 5: Ejecutar el Frontend
```powershell
ng serve
```

O también puedes usar:
```powershell
npm start
```

### Paso 6: Abrir en el Navegador
Una vez que veas el mensaje:
```
✔ Compiled successfully.
** Angular Live Development Server is listening on localhost:4200 **
```

Abre tu navegador y ve a:
```
http://localhost:4200
```

## ⚠️ IMPORTANTE: Antes de Ejecutar el Frontend

### 1. La API debe estar corriendo
Asegúrate de que la API de C# esté ejecutándose en:
```
http://localhost:5069
```

Para ejecutar la API:
```powershell
cd ApiProductos
dotnet run
```

### 2. La base de datos debe estar creada
Ejecuta el script `script_crear_tabla.sql` en MySQL Workbench si aún no lo hiciste.

## 🎯 Funcionalidades del Frontend

Una vez que esté corriendo, podrás:

✅ **Ver todos los productos** en una tabla
✅ **Crear nuevos productos** con el botón "➕ Nuevo Producto"
✅ **Editar productos** existentes con el botón "✏️ Editar"
✅ **Eliminar productos** con el botón "🗑️ Eliminar"
✅ **Validación de formularios** en tiempo real
✅ **Mensajes de éxito/error** al realizar operaciones

## 🐛 Solución de Problemas

### Error: "ng: command not found"
```powershell
npm install -g @angular/cli
```

### Error: "Cannot find module"
```powershell
cd FrontendAngular
npm install
```

### Error de CORS en el navegador
- Verifica que la API esté corriendo
- Verifica que CORS esté configurado en `Program.cs` de la API
- Abre las herramientas de desarrollador (F12) y revisa la consola

### El frontend no se conecta a la API
1. Verifica que la API esté corriendo en `http://localhost:5069`
2. Prueba abrir `http://localhost:5069/api/productos` en el navegador
3. Verifica la URL en `FrontendAngular/src/services/producto.service.ts`

## 📝 Notas

- El frontend corre en el puerto **4200** por defecto
- La API debe correr en el puerto **5069**
- Si cambias el puerto de la API, actualiza `producto.service.ts`





















