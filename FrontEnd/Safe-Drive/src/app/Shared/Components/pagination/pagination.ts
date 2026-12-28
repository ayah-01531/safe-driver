import { Component, input, output } from '@angular/core';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';


@Component({
imports: [MatPaginatorModule],
  selector: 'app-pagination',
  styleUrl: './pagination.css',
  templateUrl: './pagination.html',
})
export class Pagination {
  currentPage = input.required<number>();
  pageSize = input.required<number>();
  totalCount = input.required<number>();
  pageChange = output<PageEvent>();
    
   
}
