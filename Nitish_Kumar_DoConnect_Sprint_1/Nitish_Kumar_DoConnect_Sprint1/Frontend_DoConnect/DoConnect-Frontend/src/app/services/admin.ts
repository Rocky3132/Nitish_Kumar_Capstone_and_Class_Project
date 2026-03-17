
import { inject, Injectable, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class Admin {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:7019/api';


  pendingQuestions = signal<any[]>([]);
  pendingAnswers = signal<any[]>([]);

  private getAuthHeaders() {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  
  refreshAll() {
    this.getPendingQuestions().subscribe(data => this.pendingQuestions.set(data));
    this.getPendingAnswers().subscribe(data => this.pendingAnswers.set(data));
  }

 
  getPendingQuestions(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Question/pending`, { headers: this.getAuthHeaders() });
  }

  approveQuestion(id: number): Observable<any> {
    return this.http.patch(`${this.apiUrl}/Question/approve/${id}`, JSON.stringify("Approved"), { headers: this.getAuthHeaders() })
      .pipe(tap(() => this.refreshAll())); 
  }

  deleteQuestion(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/Question/${id}`, { headers: this.getAuthHeaders() })
      .pipe(tap(() => this.refreshAll()));
  }


  getPendingAnswers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Answer/pending`, { headers: this.getAuthHeaders() });
  }

  approveAnswer(id: number): Observable<any> {
    return this.http.patch(`${this.apiUrl}/Answer/approve/${id}`, JSON.stringify("Approved"), { headers: this.getAuthHeaders() })
      .pipe(tap(() => this.refreshAll()));
  }

  deleteAnswer(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/Answer/${id}`, { headers: this.getAuthHeaders() })
      .pipe(tap(() => this.refreshAll()));
  }
}