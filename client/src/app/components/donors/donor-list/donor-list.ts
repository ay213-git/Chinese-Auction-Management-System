
// import { Component, inject } from '@angular/core';
// import { FormsModule } from '@angular/forms';
// import { CommonModule } from '@angular/common';
// import { Observable, throwError } from 'rxjs';

// import { DonorService } from '../../../services/donorSrv/donor-service';
// import { DonorModel } from '../../../models/donor-model';
// import { Donor } from '../donor/donor';
// import { GiftService } from '../../../services/giftSrv/gift-service';
// import { GiftModel } from '../../../models/gift-model';


// @Component({
//   selector: 'app-donor-list',
//   standalone: true,
//   imports: [FormsModule, CommonModule, Donor],
//   templateUrl: './donor-list.html',
//   styleUrls: ['./donor-list.scss']
// })
// export class DonorList {
//   selectedId: number = -1;            // -1 = לא נבחר דונור
//   donors$!: Observable<DonorModel[]>;  // רשימת הדונורים
//   donor$?: Observable<DonorModel>;    // דונור נבחר
//   giftsByDonor: { [donorId: number]: GiftModel[] } = {};

//   private donorSrv = inject(DonorService);
//   private giftSrv = inject(GiftService);


//   ngOnInit(): void {
//     this.loadDonors();
//   }


//   loadDonors(): void {
//   this.donorSrv.getAll().subscribe({
//     next: donors => {
//       this.donors$ = new Observable(obs => obs.next(donors));
//       this.preloadAllGifts(donors);
//       this.selectedId = -1;
//     },
//     error: err => console.error(err)
//   });
// }
// preloadAllGifts(donors: DonorModel[]): void {
//   donors.forEach(donor => {
//     if (donor.id != null) {
//       this.giftSrv.getGiftsByDonorId(donor.id).subscribe({
//         next: gifts => {
//           this.giftsByDonor[donor.id!] = gifts;
//         },
//         error: () => {
//           this.giftsByDonor[donor.id!] = [];
//         }
//       });
//     }
//   });
// }



//   /** טוען דונור לפי מזהה */
//   loadDonor(id: number): void {
//     this.donor$ = this.donorSrv.getById(id);
//   }

//   /** פונקציה ל-*ngFor (trackBy) */
//   trackById(index: number, donor: DonorModel) {
//     return donor.id;
//   }

//   /** פתיחת עריכה */
//   openEdit(id: number | undefined): void {
//     if (id != null) {
//       this.selectedId = id;
//       this.loadDonor(id);
//     }
//   }

//   /** יצירת דונור חדש */
//   addDonor(): void {
//     this.selectedId = 0;
//     this.donor$ = undefined;
//   }

//   /** סגירת טופס עריכה */
//   closeEdit(): void {
//     this.selectedId = -1;
//     this.donor$ = undefined;
//   }

//   /** שמירת דונור (יצירה או עדכון) */
//   saveDonor(item: DonorModel): void {
//     if (this.selectedId === 0) {
//       this.donorSrv.create(item).subscribe({
//         next: () => this.loadDonors(),
//         error: (err) => console.error('Error creating donor:', err)
//       });
//     } else {
//       this.donorSrv.update(this.selectedId, item).subscribe({
//         next: () => this.loadDonors(),
//         error: (err) => console.error('Error updating donor:', err)
//       });
//     }
//   }

//   /** מחיקה */
//   delete(id: number | undefined): void {
//     if (id == null) return;
//     this.donorSrv.delete(id).subscribe({
//       next: () => this.loadDonors(),
//       error: (err) => console.error('Error deleting donor:', err)
//     });
//   }

//   /** טיפול בשגיאות */
//   handleError(error: any): Observable<never> {
//     console.error('API error:', error);
//     if (error.status === 409) {
//       // שגיאה 409 - דונור עם שם זהה כבר קיים
//       return throwError(() => new Error('The donor already exists with this name.'));
//     }
//     return throwError(() => new Error('Something went wrong with the API request.'));
//   }
// }
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Observable, throwError } from 'rxjs';

import { DonorService } from '../../../services/donorSrv/donor-service';
import { DonorModel } from '../../../models/donor-model';
import { Donor } from '../donor/donor';
import { GiftService } from '../../../services/giftSrv/gift-service';
import { GiftModel } from '../../../models/gift-model';

@Component({
  selector: 'app-donor-list',
  standalone: true,
  imports: [FormsModule, CommonModule, Donor],
  templateUrl: './donor-list.html',
  styleUrls: ['./donor-list.scss']
})
export class DonorList {
  selectedId: number = -1;            // -1 = לא נבחר דונור
  donors$!: Observable<DonorModel[]>;  // רשימת הדונורים
  donor$?: Observable<DonorModel>;    // דונור נבחר
  giftsByDonor: { [donorId: number]: GiftModel[] } = {};

  giftName: string = '';  // משתנה לאחסון שם המתנה עבור סינון

  private donorSrv = inject(DonorService);
  private giftSrv = inject(GiftService);

  ngOnInit(): void {
    this.loadDonors();
  }

  loadDonors(): void {
    this.donorSrv.getAll().subscribe({
      next: (donors: DonorModel[]) => {
        this.donors$ = new Observable(obs => obs.next(donors));
        this.preloadAllGifts(donors);
        this.selectedId = -1;
      },
      error: (err: any) => console.error(err)
    });
  }
    /** טוען דונור לפי מזהה */
  loadDonor(id: number): void {
    this.donor$ = this.donorSrv.getById(id);
  }


  filterDonorsByGift(): void {
    if (this.giftName.trim() === '') {
      this.loadDonors();  // אם לא הוזן שם, נטען מחדש את כל הדונורים
    } else {
      this.donorSrv.filterByGift(this.giftName).subscribe({
        next: (donors: DonorModel[]) => {
          this.donors$ = new Observable(obs => obs.next(donors));
        },
        error: (err: any) => console.error(err)
      });
    }
  }

  preloadAllGifts(donors: DonorModel[]): void {
    donors.forEach(donor => {
      if (donor.id != null) {
        this.giftSrv.getGiftsByDonorId(donor.id).subscribe({
          next: (gifts: GiftModel[]) => {
            this.giftsByDonor[donor.id!] = gifts;
          },
          error: () => {
            this.giftsByDonor[donor.id!] = [];
          }
        });
      }
    });
  }

  trackById(index: number, donor: DonorModel) {
    return donor.id;
  }

  openEdit(id: number | undefined): void {
    if (id != null) {
      this.selectedId = id;
      this.loadDonor(id); // תיקון כאן
    }
  }

  addDonor(): void {
    this.selectedId = 0;
    this.donor$ = undefined; // תיקון כאן
  }

  closeEdit(): void {
    this.selectedId = -1;
    this.donor$ = undefined;
  }

  saveDonor(item: DonorModel): void {
    if (this.selectedId === 0) {
      this.donorSrv.create(item).subscribe({
        next: () => this.loadDonors(),
        error: (err: any) => console.error('Error creating donor:', err)
      });
    } else {
      this.donorSrv.update(this.selectedId, item).subscribe({
        next: () => this.loadDonors(),
        error: (err: any) => console.error('Error updating donor:', err)
      });
    }
  }

  delete(id: number | undefined): void {
    if (id == null) return;
    this.donorSrv.delete(id).subscribe({
      next: () => this.loadDonors(),
      error: (err: any) => console.error('Error deleting donor:', err)
    });
  }

  handleError(error: any): Observable<never> {
    console.error('API error:', error);
    if (error.status === 409) {
      return throwError(() => new Error('The donor already exists with this name.'));
    }
    return throwError(() => new Error('Something went wrong with the API request.'));
  }
}
