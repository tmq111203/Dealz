import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { UserService } from '../../../../features/admin/user-management/services/user.service';

@Component({
  selector: 'app-navbar',
  imports: [RouterLink, CommonModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css'
})
export class NavbarComponent {
  user = {
    userId: 0,
    role: '',
  };
  constructor(private userService: UserService, private router: Router) {}

  ngOnInit(): void {
    this.userService.getCurrentUser().subscribe(
      (res) => {
        this.user.userId = res.data.userId;
        this.user.role = res.data.role;
      },
      (error) => {
        console.log("loi o day");
        //this.router.navigateByUrl('/login');
      }
    );
  }
}
