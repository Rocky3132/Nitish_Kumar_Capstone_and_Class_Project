
import { Component, inject, OnInit } from '@angular/core';

import { Admin } from '../../services/admin';


@Component({
  selector: 'app-approval-queue',
  standalone: false,
  templateUrl: './approval-queue.html',
  styleUrl: './approval-queue.css',
})
export class ApprovalQueue implements OnInit {

  constructor(public adminService: Admin) {}

  ngOnInit() {
    
    this.adminService.refreshAll();
  }
onAction(item: any, type: 'Q' | 'A', act: 'approve' | 'delete') {

  console.log("Full Data Received:", item);

  let id: number | undefined;

  if (type === 'Q') {
    id = item.questionId || item.QuestionId;
  } else {
 
    id = item.answer?.answerId ||  
         item.answer?.AnswerId ||  
         item.answerId ||          
         item.AnswerId;            
  }

  if (!id) {
    
    
    return;
  }

  if (act === 'delete' && !confirm('Are you sure?')) return;

  const obs$ = type === 'Q' 
    ? (act === 'approve' ? this.adminService.approveQuestion(id) : this.adminService.deleteQuestion(id))
    : (act === 'approve' ? this.adminService.approveAnswer(id) : this.adminService.deleteAnswer(id));

  obs$.subscribe({
    next: () => this.adminService.refreshAll(),
    error: (err) => alert("Server Error")
  });
}
}