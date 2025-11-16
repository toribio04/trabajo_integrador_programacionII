import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProductoService } from '../services/producto.service';
import { Producto } from '../models/producto.model';

interface Restaurante {
  id: number;
  nombre: string;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule, 
    FormsModule, 
    ReactiveFormsModule
  ],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  productos: Producto[] = [];
  restaurantes: Restaurante[] = [];
  productoForm: FormGroup;
  modoEdicion: boolean = false;
  productoEditando: Producto | null = null;
  mostrarFormulario: boolean = false;
  cargando: boolean = false;
  mensaje: string = '';
  tipoMensaje: 'success' | 'error' = 'success';
  restauranteSeleccionado: number | null = null;

  constructor(
    private productoService: ProductoService,
    private fb: FormBuilder
  ) {
    this.productoForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.minLength(3)]],
      precio: [0, [Validators.required, Validators.min(0.01)]],
      categoria: ['', Validators.required],
      stock: [0, [Validators.required, Validators.min(0)]],
      idRestaurante: [null, Validators.required]
    });
  }

  ngOnInit(): void {
    this.cargarRestaurantes();
    this.cargarProductos();
  }

  cargarProductos(): void {
    this.cargando = true;
    const obs = this.restauranteSeleccionado
      ? this.productoService.obtenerProductosPorRestaurante(this.restauranteSeleccionado)
      : this.productoService.obtenerProductos();

    obs.subscribe({
      next: (data) => {
        this.productos = data;
        this.cargando = false;
        this.mensaje = '';
      },
      error: (error) => {
        console.error('Error al cargar productos:', error);
        const mensajeError = error.message || 'Error al cargar los productos. Verifica que la API esté corriendo.';
        this.mostrarMensaje(mensajeError, 'error');
        this.cargando = false;
      }
    });
  }

  cargarRestaurantes(): void {
    this.restaurantes = [
      { id: 1, nombre: 'Restaurante A' },
      { id: 2, nombre: 'Restaurante B' },
      { id: 3, nombre: 'Restaurante C' }
    ];
  }

  seleccionarRestaurante(): void {
    this.cargarProductos();
  }

  abrirFormularioCrear(): void {
    this.modoEdicion = false;
    this.productoEditando = null;
    this.productoForm.reset({
      nombre: '',
      precio: 0,
      categoria: '',
      stock: 0,
      idRestaurante: this.restauranteSeleccionado
    });
    this.mostrarFormulario = true;
  }

  abrirFormularioEditar(producto: Producto): void {
    this.modoEdicion = true;
    this.productoEditando = producto;
    this.productoForm.patchValue({
      nombre: producto.nombre,
      precio: producto.precio,
      categoria: producto.categoria,
      stock: producto.stock,
      idRestaurante: producto.idRestaurante
    });
    this.mostrarFormulario = true;
  }

  cerrarFormulario(): void {
    this.mostrarFormulario = false;
    this.productoForm.reset();
    this.productoEditando = null;
  }

  guardarProducto(): void {
    if (this.productoForm.valid) {
      const productoData = this.productoForm.value;
      this.cargando = true;

      if (this.modoEdicion && this.productoEditando) {
        this.productoService.actualizarProducto(this.productoEditando.id, productoData).subscribe({
          next: () => {
            this.mostrarMensaje('Producto actualizado correctamente', 'success');
            this.cargarProductos();
            this.cerrarFormulario();
          },
          error: (error) => {
            console.error('Error al actualizar producto:', error);
            this.mostrarMensaje(error.message || 'Error al actualizar el producto', 'error');
            this.cargando = false;
          }
        });
      } else {
        this.productoService.crearProducto(productoData).subscribe({
          next: () => {
            this.mostrarMensaje('Producto creado correctamente', 'success');
            this.cargarProductos();
            this.cerrarFormulario();
          },
          error: (error) => {
            console.error('Error al crear producto:', error);
            this.mostrarMensaje(error.message || 'Error al crear el producto', 'error');
            this.cargando = false;
          }
        });
      }
    } else {
      this.mostrarMensaje('Por favor, completa todos los campos correctamente', 'error');
      Object.keys(this.productoForm.controls).forEach(key => {
        this.productoForm.get(key)?.markAsTouched();
      });
    }
  }

  eliminarProducto(id: number): void {
    if (confirm('¿Estás seguro de que deseas eliminar este producto?')) {
      this.productoService.eliminarProducto(id).subscribe({
        next: () => {
          this.mostrarMensaje('Producto eliminado correctamente', 'success');
          this.cargarProductos();
        },
        error: (error) => {
          console.error('Error al eliminar producto:', error);
          this.mostrarMensaje(error.message || 'Error al eliminar el producto', 'error');
        }
      });
    }
  }

  mostrarMensaje(mensaje: string, tipo: 'success' | 'error'): void {
    this.mensaje = mensaje;
    this.tipoMensaje = tipo;
    setTimeout(() => { this.mensaje = ''; }, 5000);
  }

  formatearPrecio(precio: number): string {
    return new Intl.NumberFormat('es-AR', { style: 'currency', currency: 'ARS' }).format(precio);
  }

  getNombreRestaurante(idRestaurante: number): string {
    const r = this.restaurantes.find(r => r.id === idRestaurante);
    return r ? r.nombre : 'Desconocido';
  }
}























