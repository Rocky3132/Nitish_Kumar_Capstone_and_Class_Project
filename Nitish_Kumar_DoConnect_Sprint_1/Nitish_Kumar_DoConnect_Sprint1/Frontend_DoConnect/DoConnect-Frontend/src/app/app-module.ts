import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { Login } from './components/login/login';
import { Footer } from './components/footer/footer';
import { Navbar } from './components/navbar/navbar';
import { Register } from './components/register/register';
import { Home } from './components/home/home';
import { QuestionDetail } from './components/question-detail/question-detail';
import { AskQuestion } from './components/ask-question/ask-question';
import { AdminDashboard } from './components/admin-dashboard/admin-dashboard';
import { ApprovalQueue } from './components/approval-queue/approval-queue';
import { FormsModule } from '@angular/forms';
import {  provideHttpClient } from '@angular/common/http';
import { RouterModule } from '@angular/router';

@NgModule({
  declarations: [
    App,
    Login,
    Footer,
    Navbar,
    Register,
    Home,
    QuestionDetail,
    AskQuestion,
    AdminDashboard,
    ApprovalQueue,
  ],
imports: [
    BrowserModule,
    FormsModule,
    AppRoutingModule,
    
    
    RouterModule.forRoot([
      { path: '', redirectTo: 'login', pathMatch: 'full' },
      { path: 'home', component: Home },
      { path: 'login', component: Login },
      { path: 'register', component: Register },
      { path: 'ask-question', component: AskQuestion },
      { path: 'question/:id', component: QuestionDetail },
      { path: 'admin', component: AdminDashboard },
      { path: 'approvals', component: ApprovalQueue },
    
    ]),
  ],
  providers: [provideBrowserGlobalErrorListeners(),
   provideHttpClient()

  ],
  bootstrap: [App],
})
export class AppModule {}
