import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TenantService } from './services/tenant'; 

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './app.html', // This points to your HTML file
  styleUrl: './app.scss'     // This points to your SCSS file
})
export class AppComponent implements OnInit {
  tenants = signal<any[]>([]);

  constructor(private tenantService: TenantService) {}

  ngOnInit() {
    this.tenantService.getTenants().subscribe({
      next: (data) => {
        this.tenants.set(data);
        console.log('Tenants loaded successfully!', this.tenants);
      },
      error: (err) => {
        console.error('API Error - Check if .NET is running and CORS is enabled:', err);
      }
    });
  }
}