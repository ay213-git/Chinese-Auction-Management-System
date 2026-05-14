
// import { Component, inject, ChangeDetectorRef } from '@angular/core';
// import { CommonModule } from '@angular/common';
// import { Observable } from 'rxjs';
// import { PurchaseService } from '../../../services/purchaseSrv/purchase-service';
// import { PurchaseModel } from '../../../models/purchase-model';
// import { GiftPurchases } from '../../../models/giftPurchases';

// // @Component({
// //   selector: 'app-admin-purchase-list',
// //   imports: [CommonModule],
// //   templateUrl: './admin-purchase.html',
// // })
// // export class AdminPurchaseList {
// //   purchases$!: Observable<PurchaseModel[]>; // Observable of purchases
// //   revenueReport: number | null = null; // Store the total revenue


// //   private purchaseSrv = inject(PurchaseService); // Injecting PurchaseService
// //   private cdr = inject(ChangeDetectorRef); // Injecting ChangeDetectorRef for change detection

// //   ngOnInit(): void {
// //     this.loadPurchases(); // Load confirmed purchases when the component initializes
// //   }

// //   // Load confirmed purchases from the server
// //   loadPurchases(): void {
// //     this.purchases$ = this.purchaseSrv.getAllConfirmedPurchases();
// //   }

// //   // Function to fetch the revenue report from the server
// //   getRevenueReport(): void {
  
// //     this.purchaseSrv.getRevenueReport().subscribe({
// //       next: (response: { totalRevenue: number }) => {
// //         console.log('API Response:', response); // Logging the response
// //         if (response && response.totalRevenue !== undefined) {
// //           this.revenueReport = response.totalRevenue; // Update revenueReport
// //           this.cdr.detectChanges(); // Manually trigger change detection if OnPush is used
// //           console.log('Updated revenueReport:', this.revenueReport); // Logging updated report
// //         } else {
// //           console.error('TotalRevenue is undefined or missing');
// //         }
       
// //       },
// //       error: (error) => {
      
// //         console.error('Error fetching revenue report', error); // Log error
// //       },
// //     });
// //   }
// // }

// @Component({
//   selector: 'app-admin-purchase-list',
//    imports: [CommonModule],
//   templateUrl: './admin-purchase.html',
// })
// export class AdminPurchase {
//  purchasesGroupedByGift$!: Observable<GiftPurchases[]>;
//  revenueReport: number | null = null; // Store the total revenue

//   private purchaseSrv = inject(PurchaseService);
//   private cdr = inject(ChangeDetectorRef);

//   ngOnInit(): void {
//     this.loadGroupedPurchases(); // ברירת מחדל מציגה רכישות מסודרות לפי מתנה
//   }

//   // טעינת רכישות מקובצות לפי מתנה
//   loadGroupedPurchases(): void {
//     this.purchasesGroupedByGift$ = this.purchaseSrv.getAllConfirmedGroupedByGift();
//   }

//   // טעינת המתנות היקרות ביותר
//   loadMostExpensiveGifts(): void {
//     this.purchasesGroupedByGift$ = this.purchaseSrv.getMostExpensiveGiftsWithPurchases();
//   }

//   // טעינת המתנות הנרכשות ביותר
//   loadMostPurchasedGifts(): void {
//     this.purchasesGroupedByGift$ = this.purchaseSrv.getMostPurchasedGifts();
//   }
  
//   // Function to fetch the revenue report from the server
//   getRevenueReport(): void {
  
//     this.purchaseSrv.getRevenueReport().subscribe({
//       next: (response: { totalRevenue: number }) => {
//         console.log('API Response:', response); // Logging the response
//         if (response && response.totalRevenue !== undefined) {
//           this.revenueReport = response.totalRevenue; // Update revenueReport
//           this.cdr.detectChanges(); // Manually trigger change detection if OnPush is used
//           console.log('Updated revenueReport:', this.revenueReport); // Logging updated report
//         } else {
//           console.error('TotalRevenue is undefined or missing');
//         }
       
//       },
//       error: (error) => {
      
//         console.error('Error fetching revenue report', error); // Log error
//       },
//     });
//   }
// }

import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';
import { PurchaseService } from '../../../services/purchaseSrv/purchase-service';
import { PurchaseModel } from '../../../models/purchase-model';
import { GiftPurchases } from '../../../models/giftPurchases';

@Component({
  selector: 'app-admin-purchase-list',
  standalone: true, // וודא שזה מוגדר אם אתה משתמש ב-Standalone
  imports: [CommonModule],
  templateUrl: './admin-purchase.html',
})
export class AdminPurchase {
  purchasesGroupedByGift$!: Observable<GiftPurchases[]>;
  revenueReport: number | null = null;

  private purchaseSrv = inject(PurchaseService);
  private cdr = inject(ChangeDetectorRef);

  ngOnInit(): void {
    this.loadGroupedPurchases();
  }

  // פונקציית עזר לחישוב סך הכמות מתוך מערך הרכישות שקיים במודל שלך
  calculateTotal(purchases: PurchaseModel[]): number {
    if (!purchases || purchases.length === 0) return 0;
    return purchases.reduce((sum, p) => sum + (p.quantity || 0), 0);
  }

  loadGroupedPurchases(): void {
    this.purchasesGroupedByGift$ = this.purchaseSrv.getAllConfirmedGroupedByGift();
  }

  loadMostExpensiveGifts(): void {
    this.purchasesGroupedByGift$ = this.purchaseSrv.getMostExpensiveGiftsWithPurchases();
  }

  loadMostPurchasedGifts(): void {
    this.purchasesGroupedByGift$ = this.purchaseSrv.getMostPurchasedGifts();
  }

  getRevenueReport(): void {
    this.purchaseSrv.getRevenueReport().subscribe({
      next: (response: any) => {
        this.revenueReport = response.totalRevenue ?? response;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error:', err)
    });
  }
}