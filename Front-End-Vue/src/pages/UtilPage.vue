<template>
  <div class="text-center">
    <div class="text-h2 q-mt-lg">Utility</div>
    <q-btn
      class="q-ma-sm"
      color="white"
      text-color="black"
      label="Load Tables"
      @click="loadTables"
    />
    <q-btn
      class="q-ma-sm"
      color="white"
      text-color="black"
      label="Load Stores"
      @click="loadStores"
    />
    <div class="status q-mt-md text-subtitle2 text-negative" text-color="red">
      {{ state.status }}
    </div>
  </div>
</template>

<script>
import { reactive } from 'vue'

export default {
  setup() {
    let state = reactive({
      status: '',
    })

    const loadTables = async () => {
      // replace ##### with the port number your ASP.Net core server is using
      let url = 'https://localhost:7193/api/Data'
      try {
        state.status = 'resetting exercise tables ...'
        let response = await fetch(`${url}`)
        state.status = await response.json()
      } catch (err) {
        console.log(err)
        state.status = `Error has occured: ${err.message}`
      }
    }

    const loadStores = async () => {
      // Load stores from the new loadstores endpoint
      let url = 'https://localhost:7193/api/Data/loadstores'
      try {
        state.status = 'loading store data ...'
        let response = await fetch(`${url}`)
        state.status = await response.json()
      } catch (err) {
        console.log(err)
        state.status = `Error has occured: ${err.message}`
      }
    }

    return {
      loadTables,
      loadStores,
      state,
    }
  },
}
</script>
