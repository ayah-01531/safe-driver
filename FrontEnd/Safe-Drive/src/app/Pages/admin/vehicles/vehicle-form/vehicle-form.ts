import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { CreateVehicles } from '../../../../Models/CreateVehicles';
import { VehiclesServices } from '../../../../Core/Services/vehicles.services';
import { updateVehucles } from '../../../../Models/updateVehicles';


@Component({
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule],
  selector: 'app-vehicle-form',
  styleUrl: './vehicle-form.css',
  templateUrl: './vehicle-form.html',
})
export class VehicleForm implements OnInit {
  ngOnInit(): void {
    if (this.isEdit) {
      if (this.data.id != undefined) {
        this.loadVehicles(this.data.id);
      }
    }
  }

  private fb = inject(FormBuilder);
  private vehicleServices = inject(VehiclesServices);
  private dialogRef = inject(MatDialogRef<VehicleForm>);


  maxYear = new Date().getFullYear() + 1;

  loadVehicles(id: number) {
    this.vehicleServices.getVehiclesById(id).subscribe({
      next: (res) => {
        this.form.patchValue({
          plateNumber: res.plateNumber,
          model: res.model,
          type: res.type,
          year: res.year,
          photoUrl: res.photoUrl!
        })

      },
      error: (err) => console.log(err)
    })
  }


  form = this.fb.nonNullable.group({
    plateNumber: ['', Validators.required],
    model: ['', Validators.required],
    type: ['', Validators.required],
    year: [null as number | null, [
      Validators.required,
      Validators.min(1990),
      Validators.max(this.maxYear),
    ]],
    photoUrl: ['']
  });

  submit() {

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const formValue = this.form.getRawValue();
    if(this.isEdit)
    {
      const Vehicles: updateVehucles = {
      plateNumber: formValue.plateNumber,
      model: formValue.model,
      type: formValue.type,
      year: formValue.year!,
      photoUrl: formValue.photoUrl



    };
    if(this.data.id==undefined)
    {
      return;
    }
      this.vehicleServices.updateVehicles(this.data.id,Vehicles).subscribe({
        next:(res)=>{
          this.dialogRef.close(true);

          console.log('vehicles update');
        },
        error:(err)=>
          console.log(err)
      })



  }
  else{
    const Vehicles: CreateVehicles = {
      plateNumber: formValue.plateNumber,
      model: formValue.model,
      type: formValue.type,
      year: formValue.year!,
      photoUrl: formValue.photoUrl



    }
    this.vehicleServices.createVehicles(Vehicles).subscribe({
      next: (res) => {
        this.dialogRef.close(true)
        console.log('vehicles Created ', res);
      }
      , error: err => console.error('API error', err),

    })



  }
}
  data = inject<{
    mode: 'create' | 'edit';
    id?: number
  }>(MAT_DIALOG_DATA)
  isEdit = this.data.mode == 'edit';

}
