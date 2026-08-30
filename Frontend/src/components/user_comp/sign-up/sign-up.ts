import { Component, OnInit, inject } from '@angular/core';
import { User } from '../../../classes/user';
import { UserService } from '../../../services/user_serv/userService';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../services/auth_serv/auth-service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-sign-up',
  imports: [FormsModule],
  templateUrl: './sign-up.html',
  styleUrl: './sign-up.css',
})
export class SignUp implements OnInit {

  private userService = inject(UserService);
  private authService = inject(AuthService);
  private router=inject(ActivatedRoute);
  private routerNavigate=inject(Router);
  user: User = {
    id: 0,
    firstName: "",
    lastName: "",
    email: "",
    password: "",
    telephone: ""
  };
  isUpdateMode: boolean = false;

  ngOnInit() {
    
    const loggedInUser = this.authService.currentUser();

    if (loggedInUser) {
      this.isUpdateMode = true;
      this.user = loggedInUser;
      console.log("משתמש מחובר זוהה בהצלחה בפרופיל (באמצעות Signal):", this.user);
    } else {
      this.isUpdateMode = false;
      this.user = { id: 0, firstName: "", lastName: "", email: "", password: "", telephone: "" };
      this.router.params.subscribe(params => {
      const email = params['email'];
      const password = params['password'];
      
      if (email && email !== 'null') {
        this.user.email = email;
      }
      if (password && password !== 'null') {
        this.user.password = password;
      }
    });
    }
  }

  onSubmit() {
    if (this.isUpdateMode) {
      this.userService.updateUser(this.user).subscribe({
        next: () => {
          this.authService.setCurrentUser(this.user);
          alert('הפרטים שלך עודכנו בהצלחה במערכת!');
        },
        error: (err) => {
          console.error("שגיאה בזמן עדכון הפרטים בשרת", err);
          alert("אופס, עדכון הנתונים נכשל.");
        }
      });

    } else {
      this.userService.createUser(this.user).subscribe({
        next: (userResponse) => {
          // 🌟 פונקציית העדכון בתוך ה-Service תדאג לעדכן את כולם שהמשתמש החדש מחובר כעת
          this.authService.setCurrentUser(userResponse);
          alert(`ברוך הבא, ${userResponse.firstName}`);
          this.routerNavigate.navigate(['/listingList']);
        },
        error: (err) => {
          console.log("נוצרה שגיאה בזמן היצירה בשרת", err);
          alert("אופס משהו השתבש בזמן השמירה");
        }
      });
    }
  }
}