import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DonorModel } from '../../models/donor-model';
import { AlertService } from '../authSrv/AlertService';

@Injectable({
  providedIn: 'root',
})
export class DonorService {
  private http: HttpClient = inject(HttpClient);
  private readonly BASE_URL = 'https://localhost:7266/api/Donor';
  private alertSrv = inject(AlertService);
  
  // יוצרת HttpHeaders עם JWT אם קיים
  private getAuthHeaders(): HttpHeaders | null {
    const token = localStorage.getItem('authToken');
    if (!token) {
        this.alertSrv.showAlert("You don't have a token. Please login first!");
      return null;
    }
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    });
  }

  // -------- CRUD בסיסי --------
  getAll(): Observable<DonorModel[]> {
    const headers = this.getAuthHeaders();
    return this.http.get<DonorModel[]>(this.BASE_URL, { headers: headers! });
  }

  getById(id: number): Observable<DonorModel> {
    const headers = this.getAuthHeaders();
    return this.http.get<DonorModel>(`${this.BASE_URL}/${id}`, { headers: headers! });
  }

  create(donor: DonorModel): Observable<DonorModel> {
    const headers = this.getAuthHeaders();
    return this.http.post<DonorModel>(this.BASE_URL, donor, { headers: headers! });
  }

  update(id: number, donor: DonorModel): Observable<DonorModel> {
    const headers = this.getAuthHeaders();
    return this.http.put<DonorModel>(`${this.BASE_URL}/${id}`, donor, { headers: headers! });
  }

  delete(id: number): Observable<void> {
    const headers = this.getAuthHeaders();
    return this.http.delete<void>(`${this.BASE_URL}/${id}`, { headers: headers! });
  }



  // -------- סינונים --------
  filterByName(name: string): Observable<DonorModel[]> {
    const headers = this.getAuthHeaders();
    const params = new HttpParams().set('name', name);
    return this.http.get<DonorModel[]>(`${this.BASE_URL}/filter/name`, { headers: headers!, params });
  }

  filterByEmail(email: string): Observable<DonorModel[]> {
    const headers = this.getAuthHeaders();
    const params = new HttpParams().set('email', email);
    return this.http.get<DonorModel[]>(`${this.BASE_URL}/filter/email`, { headers: headers!, params });
  }

  filterByGift(giftName: string): Observable<DonorModel[]> {
    const headers = this.getAuthHeaders();
    const params = new HttpParams().set('giftName', giftName);
    return this.http.get<DonorModel[]>(`${this.BASE_URL}/filter/gift`, { headers: headers!, params });
  }
  
}
