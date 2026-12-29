
import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard {

  private readonly router = inject(Router);

  readonly managementSections = [
    {
      title: 'Games',
      description: 'Manage games available in GameCart.',
      icon: '🎮'
    },
    {
      title: 'Genres',
      description: 'Manage game genres.',
      icon: '🎯'
    },
    {
      title: 'Companies',
      description: 'Manage game development companies.',
      icon: '🏢'
    },
    {
      title: 'Platforms',
      description: 'Manage gaming platforms.',
      icon: '🕹️'
    },
    {
      title: 'Operating Systems',
      description: 'Manage supported operating systems.',
      icon: '💻'
    },
    {
      title: 'System Requirements',
      description: 'Manage minimum and recommended requirements.',
      icon: '⚙️'
    },
    {
      title: 'Game Profiles',
      description: 'Manage game descriptions, logos and prices.',
      icon: '📋'
    }
  ];

  navigateToGames(): void {
    this.router.navigate(['/admin/games']);
  }

  navigateToGenres(): void {
    this.router.navigate(['/admin/genres']);
  }

  navigateToCompanies(): void {
    this.router.navigate(['/admin/companies']);
  }

  navigateToPlatforms(): void {
    this.router.navigate(['/admin/platforms']);
  }

  navigateToOperatingSystems(): void {
    this.router.navigate(['/admin/operating-systems']);
  }

  navigateToSystemRequirements(): void {
    this.router.navigate(['/admin/system-requirements']);
  }

  navigateToGameProfiles(): void {
    this.router.navigate(['/admin/game-profiles']);
  }
}
