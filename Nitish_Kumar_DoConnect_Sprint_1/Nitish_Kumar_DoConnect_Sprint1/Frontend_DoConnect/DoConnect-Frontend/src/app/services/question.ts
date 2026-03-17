import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http'; // Required for API calls
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root',
})
export class Question {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:7019/api';

  
  private getHeaders() {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }


  getApprovedQuestions(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Question/all-approved`, { 
      headers: this.getHeaders() 
    });
  }

 
  getQuestionById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/Question/${id}`, { 
      headers: this.getHeaders() 
    });
  }

  searchQuestions(query: string): Observable<any[]> {
    const params = new HttpParams().set('query', query);
    return this.http.get<any[]>(`${this.apiUrl}/Question/search`, { 
      headers: this.getHeaders(),
      params: params 
    });
  }


  getAnswersByQuestionId(id: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Answer/question-get-answer/${id}`, { 
      headers: this.getHeaders() 
    });
  }


  askQuestion(formData: FormData): Observable<any> {
  const token = localStorage.getItem('token');
  

  const headers = new HttpHeaders({
    'Authorization': `Bearer ${token}`
  
  });

  return this.http.post(`${this.apiUrl}/Question/ask`, formData, { headers });
}

  submitAnswer(formData: FormData): Observable<any> {
  const token = localStorage.getItem('token');
  
 
  const headers = new HttpHeaders({
    'Authorization': `Bearer ${token}`
  });

  return this.http.post(`${this.apiUrl}/Answer/submit-answer`, formData, { headers });
}

  

}