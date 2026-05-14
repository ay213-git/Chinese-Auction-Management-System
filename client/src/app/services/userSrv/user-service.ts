import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserModel } from '../../models/user-model';  // המודל שלך
import { AlertService } from '../authSrv/AlertService';


@Injectable({
  providedIn: 'root',
})
export class UserService {
 private http: HttpClient = inject(HttpClient);
   private alertSrv = inject(AlertService);
  
 private readonly BASE_URL = 'https://localhost:7266/api/User'; // כתובת ה-API שלך
 // פונקציה לעדכון כותרת ההתחברות
  private getAuthHeaders(): HttpHeaders {
    const token = localStorage.getItem('authToken');
    if (!token) {
        this.alertSrv.showAlert("You don't have a token. Please login first!");
      throw new Error("No auth token");
    }
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    });
  }
  // קבלת כל המשתמשים (למנהל בלבד)
  getAllUsers(): Observable<UserModel[]> {
    const headers = this.getAuthHeaders();
    return this.http.get<UserModel[]>(`${this.BASE_URL}/all`, { headers });
  }

  // יצירת משתמש
  register(user: UserModel): Observable<any> {
  return this.http.post<any>(`${this.BASE_URL}/register`, user);
}



  // עדכון משתמש
  updateUser(id: number, user: UserModel): Observable<any> {
    const headers = this.getAuthHeaders();
    return this.http.put<any>(`${this.BASE_URL}/update/${id}`, user, { headers });
  }

  // מחיקת משתמש
  deleteUser(id: number): Observable<any> {
    const headers = this.getAuthHeaders();
    return this.http.delete<any>(`${this.BASE_URL}/delete/${id}`, { headers });
  }

 
}
