import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '@/views/HomeView.vue'
import LoginView from '@/views/Login.vue'
import RegisterView from '@/views/Register.vue'
import ForumsView from '@/views/ForumsView.vue'
import ResourcesView from '@/views/ResourcesView.vue'
import MoodTrackerView from '@/views/MoodTrackerView.vue'
import ChatView from '@/views/ChatView.vue'
import ForumView from '@/views/forums/ForumView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      redirect: '/home'
    },
    {
      path: '/home',
      name: 'Home',
      component: HomeView
    },
    {
      path: '/login',
      name: 'Login',
      component: LoginView,
      meta: {
        requiresAuth: false,
        hideHeader: true
      }
    },
    {
      path: '/register',
      name: 'Register',
      component: RegisterView,
      meta: {
        requiresAuth: false,
        hideHeader: true
      }
    },
    {
      path: '/forums',
      name: 'Forums',
      component: ForumsView
    },
    {
      path: '/resources',
      name: 'Resources',
      component: ResourcesView
    },
    {
      path: '/mood-tracker',
      name: 'MoodTracker',
      component: MoodTrackerView
    },
    {
      path: '/chat',
      name: 'Chat',
      component: ChatView
    },
    {
      path: '/forums/:id',
      name: 'ForumView',
      component: () => import('../views/forums/ForumView.vue'),
      props: true
    },
    {
      path: '/forums/:sectionId/topics/:id',
      name: 'Topic',
      component: () => import('@/views/forums/TopicView.vue')
    },
    {
      path: '/register-success',
      name: 'RegisterSuccess',
      component: () => import('@/views/RegisterSuccess.vue'),
      props: (route) => ({
        email: route.query.email,
        message: route.query.message
      }),
      meta: {
        hideHeader: true,
        requiresAuth: false
      }
    },
    {
      path: '/confirm-email',
      name: 'EmailConfirmation',
      component: () => import('@/views/EmailConfirmation.vue'),
      meta: {
        hideHeader: true,
        requiresAuth: false
      }
    },
    {
      path: '/forgot-password',
      name: 'ForgotPassword',
      component: () => import('@/views/ForgotPassword.vue'),
      meta: {
        hideHeader: true,
        requiresAuth: false
      }
    },
    {
      path: '/reset-password-sent',
      name: 'ResetPasswordSent',
      component: () => import('@/views/ResetPasswordSent.vue'),
      meta: {
        hideHeader: true,
        requiresAuth: false
      }
    },
    {
      path: '/reset-password',
      name: 'ResetPassword',
      component: () => import('@/views/ResetPassword.vue'),
      meta: {
        hideHeader: true,
        requiresAuth: false
      }
    },
    {
      path: '/profile',
      name: 'Profile',
      component: () => import('@/views/Profile.vue'),
      meta: {
        requiresAuth: true
      }
    }
  ]
})

// 路由守卫
router.beforeEach((to, from, next) => {
  // 只对需要认证的页面进行验证
  if (to.meta.requiresAuth === true) {
    const token = localStorage.getItem('token')
    if (!token) {
      next('/login')
      return
    }
  }
  next()
})

export default router
