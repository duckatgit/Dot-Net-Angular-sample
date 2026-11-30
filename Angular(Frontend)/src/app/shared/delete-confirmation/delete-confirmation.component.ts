import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-delete-confirmation',
  standalone: true,
  templateUrl: './delete-confirmation.component.html',
  styleUrl: './delete-confirmation.component.css',
  imports: [CommonModule],
})
export class DeleteConfirmationComponent {
  title!: string;
  content!: string;
  constructor(
    public dialogRef: MatDialogRef<DeleteConfirmationComponent>,
    @Inject(MAT_DIALOG_DATA) public dialogData: any
  ) {}

  ngOnInit(): void {
    this.title = this.dialogData?.title;
    this.content = this.dialogData?.content;
  }

  onClick(isDelete: boolean): void {
    this.dialogRef.close(isDelete);
  }

}
