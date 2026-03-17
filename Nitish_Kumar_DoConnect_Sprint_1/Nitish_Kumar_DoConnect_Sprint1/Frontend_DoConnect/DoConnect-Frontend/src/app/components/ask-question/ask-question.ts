import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Question } from '../../services/question';

@Component({
  selector: 'app-ask-question',
  standalone: false,
  templateUrl: './ask-question.html',
  styleUrl: './ask-question.css',
})
export class AskQuestion {
 private questionService = inject(Question);
  private cdr = inject(ChangeDetectorRef);
  private router = inject(Router);

  title: string = '';
  text: string = '';
  selectedFile: File | null = null;
  
  successMessage: string = '';
  isSubmitting: boolean = false;

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
    }
  }

  submitQuestion() {
    if (!this.title.trim() || !this.text.trim()) {
      alert("Please provide both a title and description.");
      return;
    }

    this.isSubmitting = true;
    this.successMessage = ''; 

    const fd = new FormData();
    fd.append('QuestionTitle', this.title.trim());
    fd.append('QuestionText', this.text.trim());
    
    if (this.selectedFile) {
      fd.append('ImageFile', this.selectedFile, this.selectedFile.name);
    }

    this.questionService.askQuestion(fd).subscribe({
      next: (res) => {
        this.successMessage = "Question submitted successfully! It will appear on Home once an Admin approves it.";
        this.resetForm();
        this.isSubmitting = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
      
        
        if (err.status === 401) {
          alert("Session expired. Please log in again.");
          this.router.navigate(['/login']);
        } else {
          alert("Failed to submit. Check if the image is too large or if the server is offline.");
        }
        
        this.isSubmitting = false;
        this.cdr.detectChanges();
      }
    });
  }

  private resetForm() {
    this.title = '';
    this.text = '';
    this.selectedFile = null;

    const fileInput = document.querySelector('input[type="file"]') as HTMLInputElement;
    if (fileInput) {
      fileInput.value = '';
    }
  }
}