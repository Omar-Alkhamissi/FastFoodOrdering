<template>
  <q-layout view="lHh Lpr lFf">
    <q-header elevated>
      <q-toolbar>
        <q-toolbar-title>Application</q-toolbar-title>

        <!-- Menu button -->
        <q-btn flat round dense icon="reorder" class="q-ml-auto">
          <q-menu>
            <q-list style="min-width: 120px">
              <q-item clickable v-close-popup to="/">
                <q-item-section>Home</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/about">
                <q-item-section>About</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/utils">
                <q-item-section>Utils</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/categories">
                <q-item-section>Categories</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/maps">
                <q-item-section>Map Ex 3</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/storelocator">
                <q-item-section>3 Closest Stores</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/tray">
                <q-item-section>Tray</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/trayhistory">
                <q-item-section>Past Trays</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/register">
                <q-item-section>Register</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/login">
                <q-item-section>Login</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/logout">
                <q-item-section>Logout</q-item-section>
              </q-item>
            </q-list>
          </q-menu>
        </q-btn>
      </q-toolbar>
    </q-header>

    <q-page-container>
      <router-view />
    </q-page-container>

    <q-footer elevated class="bg-grey-8 text-white">
      <q-toolbar>
        <q-toolbar-title>
          <div class="text-subtitle2">
            Best viewed on mobile device — Omar Alkhamissi &copy;{{ new Date().getFullYear() }}
          </div>
        </q-toolbar-title>
      </q-toolbar>
    </q-footer>
  </q-layout>
</template>

<script>
import { defineComponent } from 'vue'

export default defineComponent({
  name: 'MainLayout',
  setup() {
    return {}
  },
})
</script>
