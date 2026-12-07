import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared.module';
import { CategoriasListComponent } from './categorias/categorias-list.componet';
import { CategoriasFormComponent } from './categorias/categorias-form.componet';


@NgModule({
  declarations: [
    CategoriasListComponent,
    CategoriasFormComponent
  ],
  imports: [SharedModule]
})
export class FeaturesModule {}