
import { Component, inject} from '@angular/core';
import { Auth } from '../../services/auth';


@Component({
  selector: 'app-admin-dashboard',
  standalone: false,
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboard {
  public auth = inject(Auth);
}
  