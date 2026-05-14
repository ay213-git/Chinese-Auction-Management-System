
import { Component, inject, OnInit } from '@angular/core';
import { GiftService } from '../../../services/giftSrv/gift-service';
import { PurchaseService } from '../../../services/purchaseSrv/purchase-service';
import { GiftModel } from '../../../models/gift-model';
import { GiftWinnerReport } from '../../../models/giftWinnerReport';
import { ActivatedRoute } from '@angular/router';
import { PurchaseModel } from '../../../models/purchase-model'; // מודל רכישה
import { AuthService } from '../../../services/authSrv/auth-service';  // ייבוא השירות
import { CommonModule } from '@angular/common';
import { AlertService } from '../../../services/authSrv/AlertService';

@Component({
  selector: 'app-gift',
  templateUrl: './gift.html',
  styleUrls: ['./gift.scss'],
  imports: [CommonModule],
})
export class Gift implements OnInit {
  gift!: GiftModel | GiftWinnerReport | null;  // המתנה הנבחרת (יכולה להיות GiftModel או GiftWinnerReport)
  quantity: number = 1; // כמות ברירת מחדל
  isWinnerReport: boolean = false; // דגל המציין אם מדובר בדו"ח זוכים
  private alertSrv = inject(AlertService);  
  private giftSrv = inject(GiftService);
  private purchaseSrv = inject(PurchaseService);
  private authSrv = inject(AuthService);  // הזרקת השירות
  private route = inject(ActivatedRoute);

  ngOnInit(): void {
    const giftId = Number(this.route.snapshot.paramMap.get('id')); // קבלת מזהה המתנה מה-URL
    this.loadGiftDetails(giftId); // טוען את פרטי המתנה
  }

  // פונקציה זו תקבל את ה-ID כפרמטר ותשאב את המתנה מהשרת
  loadGiftDetails(giftId: number): void {
    if (giftId && giftId !== 0) { // ודא שה-ID תקין
      this.giftSrv.getGiftOrWinner(giftId).subscribe(
        (response: GiftModel | GiftWinnerReport) => {
          this.gift = response;

          // אם מדובר ב-GiftWinnerReport, אז עדכן את הדגל
          if ((response as GiftWinnerReport).winnerName) {
            this.isWinnerReport = true;
          } else {
            this.isWinnerReport = false;
          }
        },
        (error) => {
          console.error('Error loading gift details:', error);
          this.alertSrv.showAlert("שגיאה בטעינת פרטי המתנה"); // קריאה לשירות הגלובלי
        }
      );
    } else {
      console.error('Invalid gift ID');
      this.alertSrv.showAlert("לא נבחרה מתנה תקינה"); // קריאה לשירות הגלובלי
      
    }
  }
  get isUser(): boolean {
    return this.authSrv.isUser();
  }

  // addToCart(): void {
  //   if (this.quantity > 0 && this.gift && (this.gift as GiftModel).id) {  // אם המתנה קיימת והכמות תקינה
  //     const giftId = (this.gift as GiftModel).id;  // קבלת ה-ID מהמתנה שנטענתה
  //     const userId = this.authSrv.getUserId();  // קבלת מזהה המשתמש באמצעות השירות

  //     const purchase: PurchaseModel = {
  //       giftId: giftId,  // ה-ID של המתנה
  //       quantity: this.quantity,
  //       userId: userId,  // הוספת ה-userId שנלקח מהשירות
  //     };

  //     this.purchaseSrv.addPurchase(purchase).subscribe({
  //       next: (purchaseResponse) => {
  //         console.log(`Gift with ID ${giftId} added to cart`);
  //         alert('The gift has been added to your cart!');
  //       },
  //       error: (err) => {
  //         console.error('Error adding gift to cart', err);
  //         alert(`There was an error adding the gift to the cart. Details: ${err.error.message || err.message}`);
  //       }
  //     });
  //   } else {
  //     alert('Please select a valid quantity or gift.');
  //   }
  // }
  addToCart(): void {
  if (this.quantity > 0 && this.gift && (this.gift as GiftModel).id !== undefined) {  // אם המתנה קיימת והכמות תקינה
    const giftId = (this.gift as GiftModel).id;  // קבלת ה-ID מהמתנה שנטענתה
    const userId = this.authSrv.getUserId();  // קבלת מזהה המשתמש באמצעות השירות

    // ודא ש-giftId הוא מסוג number
    if (typeof giftId === 'number') {
      const purchase: PurchaseModel = {
        giftId: giftId,  // ה-ID של המתנה
        quantity: this.quantity,
        userId: userId,  // הוספת ה-userId שנלקח מהשירות
      };

      this.purchaseSrv.addPurchase(purchase).subscribe({
        next: (purchaseResponse) => {
          console.log(`Gift with ID ${giftId} added to cart`);
          this.alertSrv.showAlert('The gift has been added to your cart!');
        },
        error: (err) => {
          console.error('Error adding gift to cart', err);
          this.alertSrv.showAlert(`There was an error adding the gift to the cart. Details: ${err.error.message || err.message}`);
        }
      });
    } else {
      console.error('Invalid giftId:', giftId);
      this.alertSrv.showAlert("שגיאה בהוספת המתנה לעגלה"); // קריאה לשירות הגלובלי
    }
  } else {
    this.alertSrv.showAlert("לא נבחרה כמות תקינה או מתנה"); // קריאה לשירות הגלובלי
  }
}

// addToCart(): void {
//   if (this.quantity > 0 && this.gift && (this.gift as GiftModel).id !== undefined) {  // אם המתנה קיימת והכמות תקינה
//     const giftId = (this.gift as GiftModel).id;  // קבלת ה-ID מהמתנה שנטענתה
//     const userId = this.authSrv.getUserId();  // קבלת מזהה המשתמש באמצעות השירות

//     const purchase: PurchaseModel = {
//       giftId: giftId,  // ה-ID של המתנה
//       quantity: this.quantity,
//       userId: userId,  // הוספת ה-userId שנלקח מהשירות
//     };

//     this.purchaseSrv.addPurchase(purchase).subscribe({
//       next: (purchaseResponse) => {
//         console.log(`Gift with ID ${giftId} added to cart`);
//         alert('The gift has been added to your cart!');
//       },
//       error: (err) => {
//         console.error('Error adding gift to cart', err);
//         alert(`There was an error adding the gift to the cart. Details: ${err.error.message || err.message}`);
//       }
//     });
//   } else {
//     alert('Please select a valid quantity or gift.');
//   }
// }

  // פונקציה לבדוק אם המתנה היא מסוג GiftModel
  isGiftModel(gift: GiftModel | GiftWinnerReport | null): gift is GiftModel {
    return (gift as GiftModel).category !== undefined;
  }

  // פונקציה לבדוק אם המתנה היא מסוג GiftWinnerReport
  isGiftWinnerReport(gift: GiftModel | GiftWinnerReport | null): gift is GiftWinnerReport {
    return (gift as GiftWinnerReport).winnerName !== undefined;
  }
  
}
