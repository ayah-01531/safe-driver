import { afterNextRender, Component, inject, Injector, signal } from '@angular/core';
import { UsersServices } from '../../../../Core/Services/Users.services';
import { user } from '../../../../Models/users';
import { finalize } from 'rxjs';
import { Pagination } from '../../../../Shared/Components/pagination/pagination';
import {  NgStyle } from '@angular/common';
import { createIcons, icons } from 'lucide';
import { PageEvent } from '@angular/material/paginator';



@Component({
  imports: [Pagination,  NgStyle],
  selector: 'app-users-list',
  styleUrl: './users-list.css',
  templateUrl: './users-list.html',
})
export class UsersList {
private injector = inject(Injector);
ngOnInit() :void{
          this.loadUsers();
        }
      private userServices = inject(UsersServices);
    users =signal<user[]>([]);
       isLoading = signal<boolean>(false);
       currentPage = signal<number>(1);
      pageSize = signal<number>(10);
      totalcount = signal<number>(0);
      totalPages = signal<number>(0);
      loadUsers() {
        this.isLoading.set(true);
        this.userServices.getallStudents(this.currentPage(), this.pageSize()).pipe(
          finalize(() => this.isLoading.set(false))
        ).subscribe({
        next: (response) => {
          
          this.users.set(response.items);
          this.currentPage.set(response.page);
          this.totalcount.set(response.totalCount);
          this.totalPages.set(response.totalPages);
            afterNextRender(() => createIcons({ icons }), { injector: this.injector });

        },
        error: (err) => console.error('API error', err),
      });
    }
   
 onPageChange(event: PageEvent) {
  this.currentPage.set(event.pageIndex + 1);
  this.pageSize.set(event.pageSize);
  this.loadUsers();
}
  onEdit(id: number) { }
  onDelete(id: number) { }
  
 getStatusText(isActive: boolean): string {
    return isActive ? 'Active' : 'Inactive';
  }
 getStatusStyle(isActive: boolean): Record<string, string> {
    return { color: isActive ? '#16804a' : '#d43545' };
  }
}
