import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../Core/Services/auth.services';
import { Router } from '@angular/router';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
private fb=inject(FormBuilder);
  private authService=inject(AuthService);
  private router=inject(Router);
  servererror=signal('') ;

  loginform = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  Submit() {
    if(this.loginform.invalid){
      this.loginform.markAllAsTouched();
      
    }

    this.servererror.set('');

    const body =this.loginform.getRawValue();

    this.authService.login(body).subscribe({
      next:(res)=>{

        
        if(this.authService.isAdmin())
          this.router.navigate(['/admin']  )
       else if (this.authService.isManager())
          this.router.navigate(['/manager']);
        else if (this.authService.isDriver())
           this.router.navigate(['/driver']);

      


      },
      error:(err)=>{
        console.log(err);
        if(err.status===401){
          this.servererror.set('Invalid email or password');  
        }
        else{
          this.servererror.set('An error occurred. Please try again later.');
        }
      }
    })
  }
}
