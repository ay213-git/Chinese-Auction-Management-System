// // // import { inject, Injectable } from '@angular/core';
// // // import { HttpClient, HttpHeaders } from '@angular/common/http';
// // // import { Observable } from 'rxjs';
// // // import { PurchaseModel } from '../../models/purchase-model';


// // // @Injectable({
// // //   providedIn: 'root',
// // // })
// // // export class PurchaseService {
  
// // //  private http: HttpClient = inject(HttpClient);
// // //  private readonly BASE_URL = 'https://localhost:7266/api/Purchase'; // כתובת ה-API שלך

 
// // //   // פונקציה לעדכון כותרת ההתחברות
// // //   private getAuthHeaders(): HttpHeaders {
// // //     const token = localStorage.getItem('authToken');
// // //     if (!token) {
// // //       alert("You don't have a token. Please login first!");
// // //       throw new Error("No auth token");
// // //     }
// // //     return new HttpHeaders({
// // //       'Authorization': `Bearer ${token}`,
// // //       'Content-Type': 'application/json',
// // //     });
// // //   }
// // //   // הוספת רכישה
// // //   addPurchase(purchase: PurchaseModel): Observable<any> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.post<any>(`${this.BASE_URL}`, purchase, { headers });
// // //   }

// // //   // עדכון רכישה
// // //   updatePurchase(id: number, purchase: PurchaseModel): Observable<any> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.put<any>(`${this.BASE_URL}/${id}`, purchase, { headers });
// // //   }

// // //   // קבלת רכישות ממתינות למשתמש
// // //   getUserDraftPurchases(userId: number): Observable<PurchaseModel[]> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/user/${userId}/drafts`, { headers });
// // //   }

// // //   // קבלת רכישות מאושרות למשתמש
// // //   getUserConfirmedPurchases(userId: number): Observable<PurchaseModel[]> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/user/${userId}/confirmed`, { headers });
// // //   }

// // //   // קבלת כל הרכישות המאושרות למנהל
// // //   getAllConfirmedPurchases(): Observable<PurchaseModel[]> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/admin/confirmed`, { headers });
// // //   }

// // //   // קבלת רכישה לפי ID
// // //   getPurchaseById(id: number): Observable<PurchaseModel> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.get<PurchaseModel>(`${this.BASE_URL}/${id}`, { headers });
// // //   }

// // //   // מחיקת רכישה
// // //   deletePurchase(id: number): Observable<any> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.delete<any>(`${this.BASE_URL}/${id}`, { headers });
// // //   }

// // //   // אישור רכישה
// // //   confirmPurchase(id: number): Observable<any> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.post<any>(`${this.BASE_URL}/${id}/confirm`, null, { headers });
// // //   }

// // //   // דוח הכנסות למנהל
// // //   getRevenueReport(): Observable<any> {
// // //     const headers = this.getAuthHeaders();
// // //     return this.http.get<any>(`${this.BASE_URL}/admin/revenue-report`, { headers });
// // //   }

// // // }
// // import { inject, Injectable } from '@angular/core';
// // import { HttpClient, HttpHeaders } from '@angular/common/http';
// // import { Observable } from 'rxjs';
// // import { PurchaseModel } from '../../models/purchase-model';

// // @Injectable({
// //   providedIn: 'root',
// // })
// // export class PurchaseService {

// //   private http: HttpClient = inject(HttpClient);
// //   private readonly BASE_URL = 'https://localhost:7266/api/Purchase'; // כתובת ה-API שלך

// //   // פונקציה ליצירת כותרות Authorization
// //   private getAuthHeaders(): HttpHeaders {
// //     const token = localStorage.getItem('authToken');
// //     if (!token) {
// //       alert("You don't have a token. Please login first!");
// //       throw new Error("No auth token");
// //     }
// //     return new HttpHeaders({
// //       'Authorization': `Bearer ${token}`,
// //       'Content-Type': 'application/json',
// //     });
// //   }

// //   // ================= CRUD =================

// //   addPurchase(purchase: PurchaseModel): Observable<any> {
// //     return this.http.post<any>(`${this.BASE_URL}`, purchase, { headers: this.getAuthHeaders() });
// //   }

// //   updatePurchase(id: number, purchase: PurchaseModel): Observable<any> {
// //     return this.http.put<any>(`${this.BASE_URL}/${id}`, purchase, { headers: this.getAuthHeaders() });
// //   }

// //   getPurchaseById(id: number): Observable<PurchaseModel> {
// //     return this.http.get<PurchaseModel>(`${this.BASE_URL}/${id}`, { headers: this.getAuthHeaders() });
// //   }

// //   deletePurchase(id: number): Observable<any> {
// //     return this.http.delete<any>(`${this.BASE_URL}/${id}`, { headers: this.getAuthHeaders() });
// //   }

// //   confirmPurchase(id: number): Observable<any> {
// //     return this.http.post<any>(`${this.BASE_URL}/${id}/confirm`, null, { headers: this.getAuthHeaders() });
// //   }

// //   // ================= USER-SPECIFIC =================

// //   // רכישות ממתינות של המשתמש המחובר
// //   getMyDraftPurchases(): Observable<PurchaseModel[]> {
// //     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/my/drafts`, { headers: this.getAuthHeaders() });
// //   }

// //   // רכישות מאושרות של המשתמש המחובר
// //   getMyConfirmedPurchases(): Observable<PurchaseModel[]> {
// //     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/my/confirmed`, { headers: this.getAuthHeaders() });
// //   }

// //   // ================= ADMIN-SPECIFIC =================

// //   // כל הרכישות המאושרות למנהל
// //   getAllConfirmedPurchases(): Observable<PurchaseModel[]> {
// //     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/admin/confirmed`, { headers: this.getAuthHeaders() });
// //   }

// //   // דוח הכנסות למנהל
// //   getRevenueReport(): Observable<any> {
// //     return this.http.get<any>(`${this.BASE_URL}/admin/revenue-report`, { headers: this.getAuthHeaders() });
// //   }

// // }
// import { inject, Injectable } from '@angular/core';
// import { HttpClient, HttpHeaders } from '@angular/common/http';
// import { catchError, Observable, throwError } from 'rxjs';
// import { PurchaseModel } from '../../models/purchase-model';

// @Injectable({
//   providedIn: 'root',
// })
// export class PurchaseService {

//   private http: HttpClient = inject(HttpClient);
//   private readonly BASE_URL = 'https://localhost:7266/api/Purchase'; // כתובת ה-API שלך

//   // פונקציה ליצירת כותרות Authorization
//   private getAuthHeaders(): HttpHeaders {
//     const token = localStorage.getItem('authToken');
//     if (!token) {
//       alert("You don't have a token. Please login first!");
//       throw new Error("No auth token");
//     }
//     return new HttpHeaders({
//       'Authorization': `Bearer ${token}`,
//       'Content-Type': 'application/json',
//     });
//   }

//   // ================= CRUD =================

//   // הוספת רכישה
//   addPurchase(purchase: PurchaseModel): Observable<PurchaseModel> {
//     return this.http.post<PurchaseModel>(`${this.BASE_URL}`, purchase, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // עדכון רכישה
//   updatePurchase(id: number, purchase: PurchaseModel): Observable<PurchaseModel> {
//     return this.http.put<PurchaseModel>(`${this.BASE_URL}/${id}`, purchase, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // קבלת רכישה לפי ID
//   getPurchaseById(id: number): Observable<PurchaseModel> {
//     return this.http.get<PurchaseModel>(`${this.BASE_URL}/${id}`, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // מחיקת רכישה
//   deletePurchase(id: number): Observable<void> {
//     return this.http.delete<void>(`${this.BASE_URL}/${id}`, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // אישור רכישה
//   confirmPurchase(id: number): Observable<any> {
//     return this.http.post<any>(`${this.BASE_URL}/${id}/confirm`, null, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // ================= USER-SPECIFIC =================

//   // רכישות ממתינות של המשתמש המחובר
//   getMyDraftPurchases(): Observable<PurchaseModel[]> {
//     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/my/drafts`, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // רכישות מאושרות של המשתמש המחובר
//   getMyConfirmedPurchases(): Observable<PurchaseModel[]> {
//     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/my/confirmed`, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // ================= ADMIN-SPECIFIC =================

//   // כל הרכישות המאושרות למנהל
//   getAllConfirmedPurchases(): Observable<PurchaseModel[]> {
//     return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/admin/confirmed`, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // דוח הכנסות למנהל
//   getRevenueReport(): Observable<any> {
//     return this.http.get<any>(`${this.BASE_URL}/admin/revenue-report`, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   } 

//   // רכישות מאושרות למנהל, ממוינות לפי מתנה
//   // getAllConfirmedGroupedByGift(): Observable<any> {
//   //   return this.http.get<any>(`${this.BASE_URL}/grouped-by-gift`, { headers: this.getAuthHeaders() }).pipe(
//   //     catchError(this.handleError)
//   //   );
//   // }

//   // המתנות היקרות ביותר
//   getMostExpensiveGiftsWithPurchases(): Observable<any> {
//     return this.http.get<any>(`${this.BASE_URL}/most-expensive-gifts`, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }

//   // המתנות הנרכשות ביותר
//   getMostPurchasedGifts(): Observable<GroupedPurchases[]> {
//     return this.http.get<GroupedPurchases[] >(`${this.BASE_URL}/most-purchased`, { headers: this.getAuthHeaders() }).pipe(
//       catchError(this.handleError)
//     );
//   }
//   // פונקציה לטיפול בשגיאות
//      private handleError(error: any): Observable<never> {
//       console.error('API error:', error);
//       return throwError(() => new Error('Something went wrong with the API request.'));
//     }


  
//   // פונקציה להחזרת רכישות מאושרות מקובצות לפי מתנה
//   getAllConfirmedGroupedByGift(): Observable<GroupedPurchases[]> {
//     return this.http.get<GroupedPurchases[]>(`${this.BASE_URL}/grouped-by-gift`, {
//       headers: this.getAuthHeaders(),
//     }).pipe(
//       catchError(this.handleError)
//     );
//   }

 
 
// }

// // הגדרת טיפוס עבור רכישות מקובצות לפי מתנה
//  export interface GroupedPurchases {
//   key: string; // המפתח (שם המתנה או מזהה המתנה)
//   value: PurchaseModel[]; // מערך רכישות עבור כל מתנה
// }


import { Injectable ,inject} from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { PurchaseModel } from '../../models/purchase-model'; // ייבא את המודל שלך
import { AlertService } from '../authSrv/AlertService';

@Injectable({
  providedIn: 'root'
})
export class PurchaseService {

  private readonly BASE_URL = 'https://localhost:7266/api/Purchase'; // כתובת ה-API שלך

  constructor(private http: HttpClient) {}
  private alertSrv = inject(AlertService);

  // יצירת כותרות Authorization
  private getAuthHeaders(): HttpHeaders {
    const token = localStorage.getItem('authToken');
    if (!token) {
        this.alertSrv.showAlert("You don't have a token. Please login first!");
     
      throw new Error("No auth token");
    }
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  // הוספת רכישה
  addPurchase(purchase: PurchaseModel): Observable<PurchaseModel> {
    return this.http.post<PurchaseModel>(`${this.BASE_URL}`, purchase, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // עדכון רכישה
  updatePurchase(id: number, purchase: PurchaseModel): Observable<PurchaseModel> {
    return this.http.put<PurchaseModel>(`${this.BASE_URL}/${id}`, purchase, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // קבלת רכישה לפי ID
  getPurchaseById(id: number): Observable<PurchaseModel> {
    return this.http.get<PurchaseModel>(`${this.BASE_URL}/${id}`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // מחיקת רכישה
  deletePurchase(id: number): Observable<void> {
    return this.http.delete<void>(`${this.BASE_URL}/${id}`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // אישור רכישה
  confirmPurchase(id: number): Observable<any> {
    return this.http.post<any>(`${this.BASE_URL}/${id}/confirm`, null, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // קבלת רכישות ממתינות של המשתמש
  getMyDraftPurchases(): Observable<PurchaseModel[]> {
    return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/my/drafts`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // קבלת רכישות מאושרות של המשתמש
  getMyConfirmedPurchases(): Observable<PurchaseModel[]> {
    return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/my/confirmed`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // ================= ADMIN-SPECIFIC =================

  // כל הרכישות המאושרות למנהל
  getAllConfirmedPurchases(): Observable<PurchaseModel[]> {
    return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/admin/confirmed`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // דוח הכנסות למנהל
  getRevenueReport(): Observable<any> {
    return this.http.get<any>(`${this.BASE_URL}/admin/revenue-report`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // רכישות מאושרות למנהל, ממוינות לפי מתנה
  getAllConfirmedGroupedByGift(): Observable<any> {
    return this.http.get<any>(`${this.BASE_URL}/grouped-by-gift`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // המתנות היקרות ביותר
  getMostExpensiveGiftsWithPurchases(): Observable<any> {
    return this.http.get<any>(`${this.BASE_URL}/most-expensive-gifts`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // המתנות הנרכשות ביותר
  getMostPurchasedGifts(): Observable<any> {
    return this.http.get<any>(`${this.BASE_URL}/most-purchased`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError)
    );
  }

  // טיפול בשגיאות
  private handleError(error: any): Observable<never> {
    console.error('API error:', error);
    return throwError(() => new Error('Something went wrong with the API request.'));
  }
}
  