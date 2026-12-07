import { Component, OnInit, inject } from '@angular/core';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CategoriasService } from '../../services/categorias.service';
import { Categorias } from '../../models/Categorias';
import { errorMessage } from '../../shared/form-utils';
 
@Component({
  selector: 'app-categoria-list',
  templateUrl: './categorias-list.componet.html',
  standalone: false
})
export class CategoriasListComponent implements OnInit {
  private readonly service = inject(CategoriasService);
  private readonly router = inject(Router);
  private readonly snack = inject(MatSnackBar);
 
  items: Categorias[] = [];
  columns = ['Id', 'Nombre', 'acciones'];
 
  ngOnInit(): void { this.load(); }
 
  load(): void { this.service.list().subscribe(r => (this.items = r)); }
  nuevo(): void { this.router.navigate(['/categorias/nuevo']); }
  editar(c: Categorias): void { this.router.navigate(['/categorias', c.Id]); }
  productos(c: Categorias): void { this.router.navigate(['/productos'], { queryParams: { categoriaId: c.Id } }); }
 
  eliminar(c: Categorias): void {
    if (!confirm(`¿Eliminar "${c.Nombre}"?`)) { return; }
    this.service.delete(c.Id!).subscribe({
      next: () => this.load(),
      error: e => this.snack.open(errorMessage(e), 'Cerrar', { duration: 4000 })
    });
  }
}