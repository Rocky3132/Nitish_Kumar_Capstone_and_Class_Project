import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Auth } from '../../services/auth';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.html',
  styleUrl: './login.css',
})

  export class Login {
public auth = inject(Auth);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  credentials = { Username: '', Password: '' };
  errorMessage: string = '';

  ngOnInit() {
    if (this.auth.isLoggedIn()) {
      this.redirectUser();
    }
  }

  onLogin() {
    this.errorMessage = ''; 
    this.auth.login(this.credentials).subscribe({
      next: (res) => {
       
        this.redirectUser();
      },
      error: (err) => {
       
        this.errorMessage = "Invalid Username or Password";
        this.cdr.detectChanges();
      }
    });
  }

  private redirectUser() {
    if (this.auth.userRole() === 'Admin') {
      this.router.navigate(['/admin']);
    } else {
      this.router.navigate(['/home']);
    }
  }
}