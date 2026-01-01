<template>
  <div class="text-center">
    <div class="text-h4 q-mt-lg">TomTom Map Ex1</div>
    <div class="text-h6">get lat and lon</div>
    <div>
      <q-input
        class="q-ma-lg text-h5"
        placeholder="enter current address"
        id="address"
        v-model="state.address"
      />
      <br />
      <q-btn label="Get Lat/Lon" @click="getLatLon" class="p-button-outlined" style="width: 30vw" />
    </div>
    <div class="text-negative text-title2 q-mt-lg">
      {{ state.latlon }}
    </div>
  </div>
</template>

<script>
import { reactive } from 'vue'

export default {
  setup() {
    let state = reactive({
      status: '',
      address: 'N5Y 5R6', // Default to college postal code
      latlon: '',
    })

    const getLatLon = async () => {
      try {
        console.log('Starting geocode request for:', state.address)

        // Format the address for better results - add Canada for postal codes
        let searchAddress = state.address
        if (state.address.match(/^[A-Za-z]\d[A-Za-z][\s-]?\d[A-Za-z]\d$/)) {
          // This looks like a Canadian postal code
          searchAddress = `${state.address}, Canada`
        }

        // Using OpenStreetMap Nominatim (free, no API key needed)
        let url = `https://nominatim.openstreetmap.org/search?format=json&q=${encodeURIComponent(searchAddress)}&countrycodes=ca&limit=1`
        console.log('API URL:', url)
        let response = await fetch(url)
        console.log('Response:', response)

        if (!response.ok) {
          throw new Error(`HTTP error! status: ${response.status}`)
        }

        let payload = await response.json()
        console.log('Payload:', payload)

        if (!payload || payload.length === 0) {
          throw new Error('No results found for this address')
        }

        let lat = parseFloat(payload[0].lat)
        let lon = parseFloat(payload[0].lon)
        state.latlon = `Address is at Lat ${lat} and Lon ${lon}`
        console.log('Success:', state.latlon)
      } catch (err) {
        console.error('Error occurred:', err)
        state.latlon = `Error: ${err.message}`
      }
    }

    return {
      state,
      getLatLon,
    }
  },
}
</script>
