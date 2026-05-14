
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, Input, Output, SimpleChanges } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { catchError, of } from 'rxjs';

import { DonorService } from '../../../services/donorSrv/donor-service';
import { DonorModel } from '../../../models/donor-model';

@Component({
  selector: 'app-donor',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './donor.html',
  styleUrls: ['./donor.scss']
})
export class Donor {

  private donorSrv = inject(DonorService);

  @Input() id: number = -1;              // עריכה / חדש
  @Output() saved = new EventEmitter<DonorModel>(); // הודעה להורה

  frmTask: FormGroup = new FormGroup({
    id: new FormControl(0, [Validators.required, Validators.max(99999999)]),
    name: new FormControl('', [Validators.required, Validators.minLength(2), Validators.pattern(/^[a-zA-Zא-ת ]+$/)]),
    email: new FormControl('', [Validators.required, Validators.email]),
    phone: new FormControl('', [Validators.required, Validators.minLength(10), Validators.maxLength(10), Validators.pattern(/^05\d{8}$/)]),
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (!changes['id']) return;

    if (this.id > 0) {
      // עריכה של תורם קיים
      this.donorSrv.getById(this.id).pipe(
        catchError(err => {
          console.error('Failed to load donor', err);
          return of(null);
        })
      ).subscribe(d => {
        if (d) {
          this.frmTask.patchValue({
            id: d.id,
            name: d.name,
            email: d.email,
            phone: d.phone
          });
        }
      });
    } else {
      // תורם חדש
      this.resetForm();
    }
  }

  saveTask(): void {
    if (this.frmTask.invalid) return;

    const donor: DonorModel = {
      id: this.frmTask.value.id,
      name: this.frmTask.value.name,
      email: this.frmTask.value.email,
      phone: this.frmTask.value.phone
    };

    // Emit the donor model to the parent which will perform the API create/update.
    // Prevents duplicate API calls (child + parent) which could cause 409 conflicts.
    this.saved.emit(donor);
    this.resetForm();
  }

  resetForm(): void {
    this.frmTask.reset({
      id: 0,
      name: '',
      email: '',
      phone: ''
    });
    this.frmTask.markAsPristine();
    this.frmTask.markAsUntouched();
  }
}
