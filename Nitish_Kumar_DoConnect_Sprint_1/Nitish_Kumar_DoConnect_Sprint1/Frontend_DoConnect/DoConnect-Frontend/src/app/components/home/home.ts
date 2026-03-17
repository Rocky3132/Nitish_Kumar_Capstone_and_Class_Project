import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { Question } from '../../services/question';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-home',
  standalone: false, 
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
 private questionService = inject(Question);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);
  public auth = inject(Auth); 

  filteredQuestions: any[] = []; 
  searchQuery: string = '';
  isLoading: boolean = false;

  ngOnInit() {
    if (this.auth.userRole() === 'Admin') {
      this.router.navigate(['/admin']); 
      return;
    }
    this.loadQuestions();
  }

  loadQuestions() {
    this.isLoading = true;
    this.questionService.getApprovedQuestions().subscribe({
      next: (res: any) => {
        this.filteredQuestions = Array.isArray(res) ? res : [];
        this.isLoading = false;
        this.cdr.detectChanges(); 
      },
      error: () => {
     
        this.isLoading = false;
        this.cdr.detectChanges(); 
      }
    });
  }

  onSearch() {
    const query = this.searchQuery.trim();
    
    if (!query) {
      this.loadQuestions(); 
      return;
    }

    this.isLoading = true;

    this.questionService.searchQuestions(query).subscribe({
      next: (res: any) => {
        this.filteredQuestions = Array.isArray(res) ? res : [];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
      
        this.isLoading = false;
        this.cdr.detectChanges(); 
      }
    });
  }

  viewDetails(id: number) {
    if (this.auth.isLoggedIn()) {
      this.router.navigate(['/question', id]);
    } else {
      this.router.navigate(['/login']);
    }
  }
}