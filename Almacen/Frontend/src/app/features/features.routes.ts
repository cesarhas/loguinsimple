import { Routes } from '@angular/router';
import { CategoriasListComponent } from './categorias/categorias-list.componet';
import { CategoriasFormComponent } from './categorias/categorias-form.componet';

export const FEATURE_ROUTES: Routes = [
  { path: 'categorias', component: CategoriasListComponent },
  { path: 'categorias/nuevo', component: CategoriasFormComponent },
  { path: 'categorias/:id', component: CategoriasFormComponent }
];