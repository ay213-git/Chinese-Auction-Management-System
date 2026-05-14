
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Observable, throwError } from 'rxjs';

import { GiftService } from '../../../services/giftSrv/gift-service';
import { GiftModel } from '../../../models/gift-model';
import { Present } from '../present/present';
import { AuthService } from '../../../services/authSrv/auth-service';
import { GiftWinnerReport } from '../../../models/giftWinnerReport';
import { Router } from '@angular/router';
import { AlertService } from '../../../services/authSrv/AlertService';

@Component({
  selector: 'app-gifts',
  standalone: true,
  imports: [FormsModule, CommonModule, Present],
  templateUrl: './present-list.html',
  styleUrls: ['./present-list.scss']
})
export class Gifts {
  selectedId: number = -1;            // -1 = לא נבחרה מתנה
  gifts$!: Observable<GiftModel[]>;   // רשימת מתנות
  gift$?: Observable<GiftModel>;      // מתנה נבחרת
  winnerReport$?: Observable<GiftWinnerReport[]>; 
  minPurchasers: number = 0;         // סינון לפי מספר רוכשים מינימלי
  private alertSrv = inject(AlertService);
  private giftsSrv = inject(GiftService);
  private auth = inject(AuthService);
  private router = inject(Router); // הזרקת ה-Router

  isManager() { return this.auth.isManager(); }

  ngOnInit(): void {
    this.loadGifts();
  }

  // טוען את כל המתנות
  loadGifts(): void {
    this.gifts$ = this.giftsSrv.getAll();
    this.selectedId = -1;
  }


  // פונקציה שמקבלת מספר ומחזירה את שם ה-Enum
  getCategoryName(categoryValue: any): string {
    if (categoryValue === undefined || categoryValue === null) return '';
    
    // אם ה-Enum מוגדר עם ערכים מספריים, זה יחזיר את שם המפתח
    return categoryValue[categoryValue] || 'כללי';
  }

   // פונקציית נווט לדוח הזוכים
  viewWinnersReport(): void {
    this.router.navigate(['/winners-report']);  // הנחה על מסלול דוח הזוכים
  }

  // סינון לפי מספר רוכשים
  filterByPurchasers(): void {
    if (this.minPurchasers > 0) {
      this.gifts$ = this.giftsSrv.filterByPurchasersCount(this.minPurchasers);
    } else {
      this.loadGifts();  // אם לא נמצא סינון, נציג את כל המתנות
    }
  }

  // פתיחה לעורך מתנה
  openEdit(id: number | undefined): void {
    if (id != null) {
      this.selectedId = id;
      this.gift$ = this.giftsSrv.getById(id);
    }
  }

  // הוספת מתנה חדשה
  addPresent(): void {
    this.selectedId = 0;
    this.gift$ = undefined;
  }

  // סגירת עורך המתנה
  closeEdit(): void {
    this.selectedId = -1;
    this.gift$ = undefined;
  }

  // שמירת מתנה
  saveGift(item: GiftModel): void {
    if (this.selectedId === 0) {
      this.giftsSrv.create(item).subscribe({
        next: () => this.loadGifts(),
        error: (err) => console.error('Error creating gift:', err)
      });
    } else {
      this.giftsSrv.update(this.selectedId, item).subscribe({
        next: () => this.loadGifts(),
        error: (err) => console.error('Error updating gift:', err)
      });
    }
  }

  // מחיקת מתנה
  delete(id: number | undefined): void {
    if (id == null) return;
    this.giftsSrv.delete(id).subscribe({
      next: () => this.loadGifts(),
      error: (err) => console.error('Error deleting gift:', err)
    });
  }

  // הגרלת זוכה
  drawGift(giftId: number | undefined): void {
    if (!giftId) return;

    this.giftsSrv.drawWinner(giftId).subscribe({
      next: res => {
        this.alertSrv.showAlert(`🎉 הזוכה במתנה "${res.giftName}" הוא ${res.winnerName}`);
        this.loadWinnersReport();
      },
      error: err => {
        console.error(err);
        this.alertSrv.showAlert('שגיאה בהגרלה');
      }
    });
  }

 
// טעינת דוח זוכים
  loadWinnersReport(): void {
    this.winnerReport$ = this.giftsSrv.getGiftWinnersReport();
  }


  trackById(index: number, gift: GiftModel) {
    return gift.id;
  }

  handleError(error: any): Observable<never> {
    console.error('API error:', error);
    if (error.status === 409) {
      return throwError(() => new Error('The gift name already exists. Please choose a different name.'));
    }
    return throwError(() => new Error('Something went wrong with the API request.'));
  }
}
