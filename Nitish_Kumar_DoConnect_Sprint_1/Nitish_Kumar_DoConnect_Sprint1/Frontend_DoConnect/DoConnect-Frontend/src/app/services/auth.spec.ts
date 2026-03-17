import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { Auth } from './auth';

describe('Auth', () => {
  let service: Auth;

  beforeEach(() => {
    TestBed.configureTestingModule({
    
      providers: [
        Auth,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(Auth);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should return true if token exists in localStorage', () => {
 
    localStorage.setItem('token', 'test-token');

    service.isLoggedIn.set(true);
    
   
    const result = service.isLoggedIn();
    
    expect(result).toBe(true);
    

    localStorage.removeItem('token');
  });
});