interface GroupedPurchases {
  [date: string]: PurchaseModel[];
}
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';

import { PurchaseService } from '../../../services/purchaseSrv/purchase-service';
import { PurchaseModel } from '../../../models/purchase-model';
import { AuthService } from '../../../services/authSrv/auth-service';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AlertService } from '../../../services/authSrv/AlertService';

@Component({
  selector: 'app-purchase-list',
  imports: [FormsModule, CommonModule, ReactiveFormsModule],  // הסר את Purchase אם הוא לא נדרש
  templateUrl: './purchase-list.html',
  styleUrls: ['./purchase-list.scss']
})


export class PurchaseList implements OnInit {
  private purchaseSrv = inject(PurchaseService);
  private authSrv = inject(AuthService);
  private alertSrv = inject(AlertService);

  drafts$!: Observable<PurchaseModel[]>;       // רכישות ממתינות
  confirmed$!: Observable<PurchaseModel[]>;    // רכישות מאושרות
  view: 'drafts' | 'confirmed' = 'drafts';    // הגדרת ה-view בצורה נכונה

  selectedPurchases: { [id: number]: boolean } = {};
  showCheckout: boolean = false;
  checkoutForm!: FormGroup;
  private fb = inject(FormBuilder);

groupedConfirmed: GroupedPurchases = {};

// עדכן את הפונקציה loadConfirmed:
loadConfirmed(): void {
  this.view = 'confirmed';
  this.purchaseSrv.getMyConfirmedPurchases().subscribe(purchases => {
    this.groupedConfirmed = this.groupPurchasesByDate(purchases);
  });
}

/** פונקציית עזר לקיבוץ רכישות לפי תאריך (יום/חודש/שנה) **/
private groupPurchasesByDate(purchases: PurchaseModel[]): GroupedPurchases {
  return purchases.reduce((groups: GroupedPurchases, purchase) => {
    if (!purchase.confirmedDate) return groups;
    
    // יצירת מפתח תאריך ללא שעות (למשל: 22/02/2026)
    const date = new Date(purchase.confirmedDate).toLocaleDateString('he-IL');
    
    if (!groups[date]) {
      groups[date] = [];
    }
    groups[date].push(purchase);
    return groups;
  }, {});
}

/** פונקציית עזר לקבלת המפתחות (התאריכים) לתצוגה ב-HTML **/
getConfirmedDates() {
  return Object.keys(this.groupedConfirmed);
}

  ngOnInit(): void {
    this.loadDrafts();
    this.initCheckoutForm();
  }

  
initCheckoutForm() {
  this.checkoutForm = this.fb.group({
    cardName: ['', [Validators.required, Validators.minLength(2)]],
    cardNumber: ['', [Validators.required, Validators.pattern('^[0-9]{16}$')]], // 16 ספרות
    expiry: ['', [Validators.required, Validators.pattern('^(0[1-9]|1[0-2])\/?([0-9]{2})$')]], // פורמט MM/YY
    cvv: ['', [Validators.required, Validators.pattern('^[0-9]{3,4}$')]], // 3 או 4 ספרות
    idNumber: ['', [Validators.required, Validators.pattern('^[0-9]{9}$')]] // ת"ז ישראלית
  });
}

/** אישור לכל הפריטים המסומנים - עכשיו פותח את המודאל */
confirmSelected(): void {
  const idsToConfirm = Object.keys(this.selectedPurchases)
                             .filter(id => this.selectedPurchases[+id]);

  if (idsToConfirm.length === 0) {
    this.alertSrv.showAlert("לא נבחרו פריטים לאישור!"); // קריאה לשירות הגלובלי
  
    return;
  }
  this.showCheckout = true;
}
  
  completePurchase() {
    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }
    
    // 1. חילוץ ה-IDs שסומנו ב-Checkbox
    const idsToConfirm = Object.keys(this.selectedPurchases)
                               .filter(id => this.selectedPurchases[+id])
                               .map(id => +id);

    // 2. שליחה לשרת - כל אחד בנפרד (בדיוק לפי הלוגיקה שלך)
    idsToConfirm.forEach(id => {
      this.purchaseSrv.confirmPurchase(id).subscribe({
        next: () => {
          console.log(`Purchase ${id} confirmed successfully`);
          // מוריד מהרשימה של הנבחרים כדי שלא יישאר מסומן בפעם הבאה
          delete this.selectedPurchases[id];
          
          // רק אחרי שכולם נשלחו (או האחרון), נטען מחדש
          this.loadDrafts();
        },
        error: err => console.error(`Error confirming purchase ${id}:`, err)
      });
    });

    // 3. סגירת המודאל ואיפוס
    this.showCheckout = false;
     this.alertSrv.showAlert("הפרטים התקבלו, הרכישות בתהליך אישור!");
    this.checkoutForm.reset();
  }

  
  loadDrafts(): void {
    this.view = 'drafts';
    this.drafts$ = this.purchaseSrv.getMyDraftPurchases();
    this.selectedPurchases = {};
  }

  // loadConfirmed(): void {
  //   this.view = 'confirmed';
  //   this.confirmed$ = this.purchaseSrv.getMyConfirmedPurchases();
  // }

  confirm(id: number): void {
    this.purchaseSrv.confirmPurchase(id).subscribe({
      next: () => this.loadDrafts(),
      error: (err) => console.error('Error confirming purchase:', err)
    });
  }

  delete(id: number): void {
    this.purchaseSrv.deletePurchase(id).subscribe({
      next: () => this.loadDrafts(),
      error: (err) => console.error('Error deleting purchase:', err)
    });
  }


  update(purchase: PurchaseModel): void {
    if (!purchase.id) return;

    this.purchaseSrv.updatePurchase(purchase.id, purchase).subscribe({
      next: () => {
        console.log(`Purchase ${purchase.id} updated`);
        this.loadDrafts();
      },
      error: (err) => console.error(`Error updating purchase ${purchase.id}:`, err)
    });
  }

  trackById(index: number, p: PurchaseModel) {
    return p.id;
  }
  
}
