import { Component, inject, signal, TemplateRef } from '@angular/core';
import { Pagination } from '../../../../Shared/Components/pagination/pagination';
import { VehiclesServices } from '../../../../Core/Services/vehicles.services';
import { vehicles } from '../../../../Models/vehicles';
import { finalize } from 'rxjs';
import { NgStyle } from '@angular/common';
import { LucidePen, LucideTrash2 } from '@lucide/angular';
import { MatDialog, MatDialogModule, MatDialogContent, MatDialogActions } from '@angular/material/dialog';
import { VehicleForm } from '../vehicle-form/vehicle-form';
import { MatButton } from '@angular/material/button';
import { PageEvent } from '@angular/material/paginator';


@Component({
  imports: [Pagination, NgStyle, LucidePen, LucideTrash2, MatButton, MatDialogContent, MatDialogActions,MatDialogModule],
  selector: 'app-vehicles-list',
  styleUrl: './vehicles-list.css',
  templateUrl: './vehicles-list.html',
})
export class VehiclesList {

  ngOnInit() :void{
  
        this.loadVehicles();
      }
    private vehicleServices = inject(VehiclesServices);
      readonly dialog = inject(MatDialog);

   vehicles =signal<vehicles[]>([]);
     isLoading = signal<boolean>(false);
     currentPage = signal<number>(1);
    pageSize = signal<number>(10);
    totalcount = signal<number>(0);
    totalPages = signal<number>(0);
    loadVehicles() {
      this.isLoading.set(true);
      this.vehicleServices.getallStudents(this.currentPage(), this.pageSize()).pipe(
        finalize(() => this.isLoading.set(false))
      ).subscribe({
      next: (response) => {
        
        this.vehicles.set(response.items);
        this.currentPage.set(response.page);
        this.totalcount.set(response.totalCount);
        this.totalPages.set(response.totalPages);
      },
      error: (err) => console.error('API error', err),
    });
  }
 
onPageChange(event: PageEvent) {
  this.currentPage.set(event.pageIndex + 1);
  this.pageSize.set(event.pageSize);
  this.loadVehicles();
}

getTypeStyle(type: string) {
  const styles: Record<string, { background: string; color: string }> = {
    Van:   { background: '#e0efff', color: '#1d5fbf' },
    Car:   { background: '#dcf5f3', color: '#0f766e' },
    Truck: { background: '#e9e7fb', color: '#4f46a5' },
  };
  return styles[type];
}
openUpdateDialog(id:number)
{
  this.dialog.open(VehicleForm,{
    data:
    {
      mode:'edit',
      id:id
    }
  })
  .afterClosed()
    .subscribe(saved => {
      if (saved) this.loadVehicles();
    });


}
onDelete(id:number){
  this.vehicleServices.deleteVehicle(id).subscribe({
    next:(res)=>
    {
      console.log('vehicles delete ');
      this.loadVehicles();
    },
    error:(err)=>
      console.log(err)

  })
  
}
openDialog(): void {
    const dialogRef = this.dialog.open(VehicleForm,{
      width:'550px',
      data:{
        mode:'create'
      }
    })
    .afterClosed()
    .subscribe(saved => {
      if (saved) this.loadVehicles();
    });

   
  }
  confirmDialog(id: number,template: TemplateRef<any>) {
    const dialogRef=this.dialog.open(template,{
      width:'500px'
    });
    dialogRef.afterClosed().subscribe((res=>{
      if(res==true)
        this.onDelete(id);
      

    }))
}

}



