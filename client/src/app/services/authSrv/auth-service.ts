
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { jwtDecode } from "jwt-decode";  // שימוש ב-import הנכון של jwtDecode
import { AlertService } from './AlertService';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private BASE_URL = 'https://localhost:7266/api/Auth';
  private httpClient: HttpClient = inject(HttpClient);

  private alertSrv = inject(AlertService); // הזרקת שירות האלרט

  login(email: string, password: string): Observable<string | null> {
    return this.httpClient.post<{ token: string }>(`${this.BASE_URL}/login`, { email, password }).pipe(
      map((response) => {
        localStorage.setItem('authToken', response.token);
        this.alertSrv.showAlert('התחברות הצליחה! ברוך הבא 🌟'); // שימוש באלרט היפה
        return response.token;
      }),
      catchError((error) => {
        this.alertSrv.showAlert('אופס! המייל או הסיסמה לא נכונים'); // הודעת שגיאה יפה
        return of(null);
      })
    );
  }
  // ... שאר הקוד

  // לוגין - מחזיר Observable כדי שיהיה ניתן להתממשק בצורה אסינכרונית
  // login(email: string, password: string): Observable<string | null> {
  //   return this.httpClient.post<{ token: string }>(`${this.BASE_URL}/login`, { email, password }).pipe(
  //     map((response) => {
  //       localStorage.setItem('authToken', response.token);
  //       alert('ההתחברות הצליחה!');
  //       return response.token;  // מחזיר את הטוקן
  //     }),
  //     catchError((error) => {
  //       alert('שגיאה בהתחברות: ' + error.message);
  //       return of(null);  // במקרה של שגיאה, מחזיר null
  //     })
  //   );
  // }

  // יציאה - מחיקת הטוקן מה-localStorage
  logout(): void {
    localStorage.removeItem('authToken');
  }

  // קבלת הטוקן מה-localStorage
  getToken(): string | null {
    return localStorage.getItem('authToken');
  }

  // קבלת התפקיד (role) מתוך הטוקן
  // getRole(): string | null {
  //   const token = this.getToken();
  //   if (!token) return null;
  //   try {
  //     const decoded: any = jwtDecode(token); // דקריפטציה של הטוקן
  //     return decoded.role || null;  // מחזיר את התפקיד אם קיים
  //   } catch (error) {
  //     return null;  // במקרה של שגיאה, מחזיר null
  //   }
  // }
  getRole(): string | null {
  const token = this.getToken();
  if (!token) return null;

  try {
    const decoded: any = jwtDecode(token);

    return decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || null;

  } catch (error) {
    return null;
  }
}


  // בדיקת אם המשתמש מחובר
  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  // בדיקת אם המשתמש הוא "user"
  isUser(): boolean {
    return this.getRole() === 'user';
  }

  // בדיקת אם המשתמש הוא "manager"
  isManager(): boolean {
    return this.getRole() === 'manager';
  }
 
getUserId(): number {
    const token = this.getToken();
    if (!token) throw new Error('No token');
    
    const payload = JSON.parse(atob(token.split('.')[1]));
    console.log(payload); // הדפסת ה-payload כאן כדי לראות מה יש בו
    
    // חיפוש ה-userId ב-claim המתאים
    const userId = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];
    
    if (!userId) {
        throw new Error('Token payload is missing userId');
    }

    return parseInt(userId, 10); // מחזיר את ה-userId כ-number
}

}


