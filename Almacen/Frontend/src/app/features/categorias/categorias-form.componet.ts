import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CategoriasService } from '../../services/categorias.service';
import { errorText, showServerErrors } from '../../shared/form-utils';
 
@Component({
  selector: 'app-categoria-form',
  templateUrl: './categorias-form.componet.html',
  standalone: false
})
export class CategoriasFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(CategoriasService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
 
  readonly errorText = errorText;
  id: number | null = null;
  error: string | null = null;
 
  form = this.fb.group({
    Nombre: ['', [Validators.required, Validators.maxLength(100)]]
  });
 
  ngOnInit(): void {
    const p = this.route.snapshot.paramMap.get('id');
    if (p && p !== 'nuevo') {
      this.id = Number(p);
      this.service.get(this.id).subscribe(c => this.form.patchValue({ Nombre: c.Nombre }));
    }
  }
 
  guardar(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const body = { Nombre: this.form.value.Nombre! };
    const req = this.id ? this.service.update(this.id, body) : this.service.create(body);
    req.subscribe({
      next: () => this.router.navigate(['/categorias']),
      error: e => (this.error = showServerErrors(this.form, e))
    });
  }
 
  cancelar(): void { this.router.navigate(['/categorias']); }
}