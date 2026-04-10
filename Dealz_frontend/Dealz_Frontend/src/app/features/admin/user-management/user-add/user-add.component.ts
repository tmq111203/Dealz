import { Component } from '@angular/core';
import { UserService } from '../services/user.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-user-add',
  imports: [FormsModule],
  templateUrl: './user-add.component.html',
  styleUrl: './user-add.component.css'
})
export class UserAddComponent {
    user = {
    email: '',
    passwordHash: '',
    status: true,
    role: 'customer',
  };
  constructor(private userService: UserService) { }

  ngOnInit() {
  }

  submitForm() {
    if (!this.user.email || !this.user.passwordHash) {
      alert("Vui lòng nhập đủ thông tin yêu cầu!");
      return;
    }

    this.userService.addUser(this.user).subscribe(
      (response) => {
        alert("Thêm người dùng thành công!");
        window.location.reload();
      },
      (error) => {
        alert(error.error.message)
      }
    );
  }
}
