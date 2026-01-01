// routes.js - This file should only export the routes array
const routes = [
  {
    path: '/',
    component: () => import('layouts/MainLayout.vue'),
    children: [
      // Home Page (default)
      {
        path: '/',
        name: 'home',
        component: () => import('pages/HomePage.vue'),
      },
      // About Page
      {
        path: '/about',
        name: 'about',
        component: () => import('pages/AboutPage.vue'),
      },
      // Util Page
      {
        path: '/utils',
        name: 'util',
        component: () => import('pages/UtilPage.vue'),
      },
      // Categories Page
      {
        path: '/categories',
        name: 'category',
        component: () => import('pages/CategoryListPage.vue'),
      },
      // Tray Page
      {
        path: '/tray',
        name: 'tray',
        component: () => import('pages/TrayPage.vue'),
      },
      // NEW: Tray History Page
      {
        path: '/trayhistory',
        name: 'trayhistory',
        component: () => import('pages/TrayHistoryPage.vue'),
      },
      // Register Page
      {
        path: '/register',
        name: 'register',
        component: () => import('pages/RegisterPage.vue'),
      },
      // Login Page
      {
        path: '/login',
        name: 'login',
        component: () => import('pages/LoginPage.vue'),
      },
      // Logout Page
      {
        path: '/logout',
        name: 'logout',
        component: () => import('pages/LogoutPage.vue'),
      },
      // Maps route - Map Exercises
      {
        path: '/maps',
        name: 'maps',
        component: () => import('pages/MapEx3Page.vue'),
      },
      // Store Locator - Main Lab Component
      {
        path: '/storelocator',
        name: 'storelocator',
        component: () => import('pages/StoreLocator.vue'),
      },
    ],
  },

  // Always leave this as last one (404)
  {
    path: '/:catchAll(.*)*',
    component: () => import('pages/ErrorNotFound.vue'),
  },
]

export default routes
