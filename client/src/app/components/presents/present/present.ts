
import { Component, EventEmitter, inject, Input, Output, SimpleChanges } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { catchError, of } from 'rxjs';
import { CommonModule } from '@angular/common';

import { GiftService } from '../../../services/giftSrv/gift-service';
import { DonorService } from '../../../services/donorSrv/donor-service';
import { DonorModel } from '../../../models/donor-model';
import { GiftModel } from '../../../models/gift-model';

@Component({
  selector: 'app-present',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './present.html',
  styleUrls: ['./present.scss']
})
export class Present {
  private giftSrv = inject(GiftService);
  private donorSrv = inject(DonorService);

  @Input() id: number = -1; 
  @Output() saved = new EventEmitter<GiftModel>(); 

  listDonor: DonorModel[] = []; 
  categories: string[] = [];
  imageList: string[] = [
  'Bugaboo Fox Cub stroller + accessories.jpg',
  'City-Car.jpg',
  'computer.jpg',
  "Designer Children's Bedroom.jpg",
  'Designer Master Bedroom.jpg',
  'Diamond Ring at Feinstein.jpg',
  'Family Summer Vacation in Europe.jpg',
  'Gas for a year.jpg',
  'Kitchen Renovations by Inside.jpg',
  'luxury-car.jpg',
  'Magical Vacation for 2 in Prague.jpg',
  'NIS4,000 Biscalla Catering.jpg',
  'NIS5,000 at IL Makiage.jpg',
  'NIS5,000 for toys and games at Kindertoys.jpg',
  'NIS5,000 Milenni Chocolates & Gifts.jpg',
  'NIS10,000 at Jacobowitz Jewelry.jpg',
  'NIS12,000 at Osher Ad.jpg',
  'One year Mortgage Payments.jpg',
  'Vacation for 2 in Georgia, FSU.jpg'];

  frmPresent: FormGroup = new FormGroup({
    id: new FormControl(0, [Validators.required, Validators.max(999999999)]),
    presentName: new FormControl('', [Validators.required, Validators.minLength(2)]),
    donor: new FormControl(null, [Validators.required]),
    description: new FormControl(''),
    price: new FormControl(10, [Validators.required, Validators.min(10)]),
    category: new FormControl(''),
    imagePath: new FormControl('') // 🟢 חדש
  });

  ngOnInit(): void {
    this.donorSrv.getAll().subscribe(donors => this.listDonor = donors);
    this.giftSrv.getAllCategories().subscribe(cats => this.categories = cats);
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (!changes['id']) return;

    if (this.id > 0) {
      this.giftSrv.getById(this.id).pipe(
        catchError(err => { console.error('Failed to load gift', err); return of(null); })
      ).subscribe(p => {
        if (p) {
          this.frmPresent.patchValue({
            id: p.id,
            presentName: p.name,
            donor: p.donorId,
            description: p.description,
            price: p.price,
            category: p.category || '',
            imagePath: p.imagePath || '' // 🟢 חדש
          });
        }
      });
    } else {
      this.resetForm();
    }
  }

  savePresent(): void {
    if (this.frmPresent.invalid) return;

    const p: GiftModel = {
      id: this.frmPresent.value.id,
      name: this.frmPresent.value.presentName,
      donorId: this.frmPresent.value.donor,
      description: this.frmPresent.value.description,
      price: this.frmPresent.value.price,
      category: this.frmPresent.value.category ? Number(this.frmPresent.value.category) : undefined,
      imagePath: this.frmPresent.value.imagePath // 🟢 חדש
    };

    this.saved.emit(p);
    this.resetForm();
  }

  resetForm(): void {
    this.frmPresent.reset({
      id: 0,
      presentName: '',
      donor: null,
      description: '',
      price: 10,
      category: '',
      imagePath: '' // 🟢 חדש
    });
    this.frmPresent.markAsPristine();
    this.frmPresent.markAsUntouched();
  }
}
