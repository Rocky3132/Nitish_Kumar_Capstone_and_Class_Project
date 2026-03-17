import { ChangeDetectorRef, Component, inject, signal } from '@angular/core';
import { Auth} from '../../services/auth';
import { Router } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.html',
  styleUrl: './register.css',
})

export class Register {
 
 private auth = inject(Auth);
  private router = inject(Router);

  
  
  private cdr = inject(ChangeDetectorRef); 

  userData = { Username: '', Password: '' };
  successMessage: string = '';
  errorMessage: string = '';

  onRegister() {
    this.successMessage = '';
    this.errorMessage = '';

    this.auth.register(this.userData).subscribe({
      next: (res) => {
        this.successMessage = "Registration Successful! Redirecting...";
        this.cdr.detectChanges(); 

        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 2000);
      },
      error: (err) => {
      
        this.errorMessage = typeof err.error === 'string' ? err.error : "Registration failed.";
        this.cdr.detectChanges(); 
      }
    });
  }
}