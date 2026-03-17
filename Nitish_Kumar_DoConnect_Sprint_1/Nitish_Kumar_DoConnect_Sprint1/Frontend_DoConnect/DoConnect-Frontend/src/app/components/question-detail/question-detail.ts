import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router'; // Added Router
import { Question } from '../../services/question';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-question-detail',
  standalone: false,
  templateUrl: './question-detail.html',
  styleUrl: './question-detail.css',
})
export class QuestionDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router); 
  private questionService = inject(Question);
  private cdr = inject(ChangeDetectorRef);
  public auth = inject(Auth);

  questionId!: number;
  question: any = null;
  answers: any[] = [];
  isLoading: boolean = true;

  newAnswerText: string = '';
  selectedFile: File | null = null;
  successMessage: string = ''; 

  ngOnInit() {
    this.route.paramMap.subscribe((params) => {
      const id = params.get('id');
      if (id) {
        this.questionId = Number(id);
        this.loadData();
      }
    });
  }

  loadData() {
    this.isLoading = true;
    this.question = null;
    this.answers = [];

    setTimeout(() => {
      this.questionService.getQuestionById(this.questionId).subscribe({
        next: (res) => {
          this.question = Array.isArray(res) ? res[0] : res;
          this.fetchAnswers();
        },
        error: (err) => {
         
          this.isLoading = false;
          this.cdr.detectChanges();
        },
      });
    }, 200);
  }

  fetchAnswers() {
    this.questionService.getAnswersByQuestionId(this.questionId).subscribe({
      next: (res) => {
        const data = Array.isArray(res) ? res.flat() : [];
        this.answers = data.sort((a: any, b: any) => b.AnswerId - a.AnswerId);
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
     
        this.isLoading = false;
        this.cdr.detectChanges();
      },
    });
  }

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

  submitAnswer() {
    if (!this.newAnswerText.trim()) {
      alert("Please write an answer before submitting.");
      return;
    }

    const token = localStorage.getItem('token'); 
    if (!token) {
      alert("Session expired. Please login again.");
      this.router.navigate(['/login']);
      return;
    }

    const fd = new FormData();
    fd.append('AnswerText', this.newAnswerText);
    fd.append('QuestionId', this.questionId.toString());

    if (this.selectedFile) {
      fd.append('ImageFile', this.selectedFile, this.selectedFile.name);
    }

    this.questionService.submitAnswer(fd).subscribe({
      next: (res) => {
        this.successMessage = 'Answer submitted successfully!';
        this.newAnswerText = '';
        this.selectedFile = null;
        this.fetchAnswers();

        setTimeout(() => {
          this.successMessage = '';
          this.cdr.detectChanges();
        }, 3000);

        this.cdr.detectChanges();
      },
      error: (err) => {
      
        if (err.status === 401) {
          alert("Unauthorized. Your login session may have expired.");
        } else {
          alert("Error submitting answer. Please check your connection.");
        }
      },
    });
  }
}