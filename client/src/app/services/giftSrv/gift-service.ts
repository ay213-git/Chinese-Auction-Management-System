
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { GiftModel } from '../../models/gift-model';
import { GiftWinnerReport } from '../../models/giftWinnerReport';
import { catchError } from 'rxjs/operators';
import { AlertService } from '../authSrv/AlertService';


@Injectable({
  providedIn: 'root',
})
export class GiftService {
  private http: HttpClient = inject(HttpClient);
  private readonly BASE_URL = 'https://localhost:7266/api/Gift';
  private alertSrv = inject(AlertService);

  
  // פונקציה לבדוק אם יש token ולהחזיר את ה-headers
  private getAuthHeaders(): HttpHeaders | null {
    const token = localStorage.getItem('authToken');
    if (!token) {
        // this.alertSrv.showAlert("You don't have a token. Please login first!");
              // alert("You don't have a token. Please login first!");

      return null;  // החזרת null אם אין token
    }
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    });
  }

  // קבלת כל המתנות
  getAll(): Observable<GiftModel[]> {
    // const headers = this.getAuthHeaders();
    // if (!headers) {
    //   return throwError('Authorization header is missing');
    // }
    return this.http.get<GiftModel[]>(this.BASE_URL).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }
  //, { headers }
  // פונקציה להבאת קטגוריות מהשרת
getAllCategories(): Observable<string[]> {
  // const headers = this.getAuthHeaders();
  // if (!headers) return throwError('Authorization header is missing');

  return this.http.get<string[]>(`${this.BASE_URL}/categories`).pipe(
    catchError(this.handleError)
  );
}



  // קבלת מתנה לפי מזהה
  getById(id: number): Observable<GiftModel> {
    const headers = this.getAuthHeaders();
    // if (!headers) {
    //   return throwError('Authorization header is missing');
    // }
    return this.http.get<GiftModel>(`${this.BASE_URL}/${id}`).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }

  // יצירת מתנה חדשה
  create(gift: GiftModel): Observable<GiftModel> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      return throwError('Authorization header is missing');
    }
    return this.http.post<GiftModel>(this.BASE_URL, gift, { headers }).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }

  // עדכון מתנה
  update(id: number, gift: GiftModel): Observable<GiftModel> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      return throwError('Authorization header is missing');
    }
    return this.http.put<GiftModel>(`${this.BASE_URL}/${id}`, gift, { headers }).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }

  // מחיקת מתנה
  delete(id: number): Observable<void> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      return throwError('Authorization header is missing');
    }
    return this.http.delete<void>(`${this.BASE_URL}/${id}`, { headers }).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }

  // סינון מתנות לפי קטגוריה
  filterByCategory(category: string): Observable<GiftModel[]> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      return throwError('Authorization header is missing');
    }
    const params = new HttpParams().set('category', category);
    return this.http.get<GiftModel[]>(`${this.BASE_URL}/filter/category`, { headers, params }).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }

  // סינון מתנות לפי שם
  filterByName(name: string): Observable<GiftModel[]> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      return throwError('Authorization header is missing');
    }
    const params = new HttpParams().set('name', name);
    return this.http.get<GiftModel[]>(`${this.BASE_URL}/filter/name`, { headers, params }).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }
    getGiftsByDonorId(donorId: number): Observable<GiftModel[]> {
    const headers = this.getAuthHeaders();
    return this.http.get<GiftModel[]>(`${this.BASE_URL}/donor/${donorId}`, { headers: headers! });
  }

  // סינון מתנות לפי שם התורם
  filterByDonorName(donorName: string): Observable<GiftModel[]> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      return throwError('Authorization header is missing');
    }
    const params = new HttpParams().set('donorName', donorName);
    return this.http.get<GiftModel[]>(`${this.BASE_URL}/filter/donor`, { headers, params }).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }

  // סינון מתנות לפי מספר רוכשים מינימלי
  filterByPurchasersCount(min: number): Observable<GiftModel[]> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      return throwError('Authorization header is missing');
    }
    const params = new HttpParams().set('min', min.toString());
    return this.http.get<GiftModel[]>(`${this.BASE_URL}/filter/purchasers`, { headers, params }).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }

  // הגרלת זוכה
  drawWinner(giftId: number): Observable<GiftWinnerReport> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      return throwError('Authorization header is missing');
    }
    return this.http.post<GiftWinnerReport>(`${this.BASE_URL}/draw/${giftId}`, {}, { headers }).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }

  // קבלת דו"חות זוכים
  getGiftWinnersReport(): Observable<GiftWinnerReport[]> {
    const headers = this.getAuthHeaders();
   
    return this.http.get<GiftWinnerReport[]>(`${this.BASE_URL}/gift-winners-report`).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }
   getGiftOrWinner(id: number): Observable<GiftModel | GiftWinnerReport> {
    const headers = this.getAuthHeaders();
    // if (!headers) {
    //   return throwError('Authorization header is missing');
    // }
    return this.http.get<GiftModel | GiftWinnerReport>(`${this.BASE_URL}/GiftOrWinner/${id}`).pipe(
      catchError(this.handleError)  // טיפול בשגיאות
    );
  }
// // פונקציית עזר חדשה להצגת שגיאה בטוחה
private handleError(error: any): Observable<never> {

  setTimeout(() => {
    this.alertSrv.showAlert("You don't have a token. Please login first!");
  }, 0); // ה-0 מבטיח שזה יקרה אחרי שהרינדור הנוכחי יסתיים
   console.error('API error:', error);
  return throwError(() => new Error('Authorization header is missing'));
}

 
}
