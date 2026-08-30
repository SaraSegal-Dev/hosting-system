import { Component, inject } from '@angular/core';
import { SigninRequest } from '../../../classes/signin-request';
import { UserService } from '../../../services/user_serv/userService';
import { AuthService } from '../../../services/auth_serv/auth-service';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-sign-in',
  imports: [FormsModule,RouterModule],
  templateUrl: './sign-in.html',
  styleUrl: './sign-in.css',
})
export class SignIn {
  loginData:SigninRequest={
    email:"",
    password:""
  }
  private userService = inject(UserService);
  private authService = inject(AuthService);
  private  router=inject(Router);
  onSubmit(){
  this.userService.signin(this.loginData).subscribe({
    next: (userResponse) => {
      this.authService.setCurrentUser(userResponse); 
      alert(`ברוך הבא, ${userResponse.firstName}`)
      this.router.navigate(['/listingList']);
    },
    error:(err)=>{
        console.error("שגיאה בזמן ההתחברות בשרת:", err);
        alert("ההתחברות נכשלה. אנא בדקו את המייל והסיסמה ונסו שוב.");
      }
  });
}
}
