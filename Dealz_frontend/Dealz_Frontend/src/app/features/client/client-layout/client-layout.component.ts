import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { FooterComponent } from '../../../core/components/common/footer/footer.component';
import { HeaderComponent } from '../../../core/components/common/header/header.component';

@Component({
  selector: 'app-client-layout',
  imports: [RouterOutlet, HeaderComponent, FooterComponent],
  templateUrl: './client-layout.component.html',
  styleUrl: './client-layout.component.css'
})
export class ClientLayoutComponent {

}
